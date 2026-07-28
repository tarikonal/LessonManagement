using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.Parent;
using Domain.DTOs.Payment;
using Domain.DTOs.Installment;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services
{
    public class ParentPortalService : IParentPortalService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IVirtualPosService _posService;
        private readonly UserManager<IdentityUser> _userManager;

        public ParentPortalService(AppDbContext context, IMapper mapper, IVirtualPosService posService, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _mapper = mapper;
            _posService = posService;
            _userManager = userManager;
        }

        private async Task<Parent> GetParentByPortalUserAsync(string portalUserId)
        {
            var parent = await _context.Parents
                .Include(p => p.StudentParents)
                    .ThenInclude(sp => sp.Student)
                .FirstOrDefaultAsync(p => p.PortalUserId == portalUserId);

            if (parent == null)
            {
                // Attempt to auto-pair by matching Username, Email, or Phone
                var user = await _userManager.FindByIdAsync(portalUserId);
                if (user != null)
                {
                    parent = await _context.Parents
                        .Include(p => p.StudentParents)
                            .ThenInclude(sp => sp.Student)
                        .FirstOrDefaultAsync(p => p.Email == user.Email || p.Phone == user.PhoneNumber || p.Name == user.UserName);

                    if (parent != null)
                    {
                        parent.PortalUserId = portalUserId;
                        _context.Parents.Update(parent);
                        await _context.SaveChangesAsync();
                    }
                }
            }

            if (parent == null)
            {
                throw new Exception("Veli profili bulunamadı.");
            }

            return parent;
        }

        public async Task<ParentDto> GetParentProfileAsync(string portalUserId)
        {
            var parent = await GetParentByPortalUserAsync(portalUserId);
            return _mapper.Map<ParentDto>(parent);
        }

        public async Task<List<ParentStudentDto>> GetMyChildrenAsync(string portalUserId)
        {
            var parent = await GetParentByPortalUserAsync(portalUserId);
            return _mapper.Map<List<ParentStudentDto>>(parent.StudentParents);
        }

        public async Task<List<PaymentDto>> GetMyPaymentsAsync(string portalUserId)
        {
            var parent = await GetParentByPortalUserAsync(portalUserId);
            var payments = await _context.Payments
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Lesson)
                .Where(p => p.ParentId == parent.Id)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return _mapper.Map<List<PaymentDto>>(payments);
        }

        public async Task<List<InstallmentDto>> GetMyInstallmentsAsync(string portalUserId)
        {
            var parent = await GetParentByPortalUserAsync(portalUserId);
            var studentIds = parent.StudentParents.Select(sp => sp.StudentId).ToList();

            var installments = await _context.Installments
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Student)
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Lesson)
                .Where(i => studentIds.Contains(i.PaymentPlan.Enrollment.StudentId) && i.PaidAmount < i.Amount)
                .OrderBy(i => i.DueDate)
                .ToListAsync();

            return _mapper.Map<List<InstallmentDto>>(installments);
        }

        public async Task<OnlinePaymentResultDto> PayInstallmentsOnlineAsync(string portalUserId, ProcessOnlinePaymentDto dto)
        {
            var parent = await GetParentByPortalUserAsync(portalUserId);
            dto.ParentId = parent.Id;

            // 1. Process Virtual POS transaction
            var posResult = await _posService.ProcessPaymentAsync(dto);
            if (!posResult.Success)
            {
                return new OnlinePaymentResultDto
                {
                    Success = false,
                    Message = "Sanal POS hatası: " + posResult.Message
                };
            }

            // 2. record payment in database
            // Fetch installments to pay
            var installments = await _context.Installments
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                .Where(i => dto.InstallmentIds.Contains(i.Id))
                .ToListAsync();

            decimal remainingPaymentAmount = dto.Amount;

            foreach (var inst in installments.OrderBy(i => i.DueDate))
            {
                if (remainingPaymentAmount <= 0) break;

                decimal installmentOwed = inst.Amount - inst.PaidAmount;
                decimal paymentForThisInstallment = Math.Min(installmentOwed, remainingPaymentAmount);

                if (paymentForThisInstallment <= 0) continue;

                // Create payment transaction
                var payment = new Payment
                {
                    EnrollmentId = inst.PaymentPlan.EnrollmentId,
                    InstallmentId = inst.Id,
                    ParentId = parent.Id,
                    Amount = paymentForThisInstallment,
                    PaymentDate = DateTime.UtcNow,
                    PaymentMethod = PaymentMethod.Online,
                    PosTransactionId = posResult.TransactionId,
                    TransactionReference = "Online Ödeme - Sanal POS",
                    Status = PaymentStatus.Completed,
                    Notes = $"Taksit #{inst.InstallmentNumber} Online Ödeme",
                    EklemeTarihi = DateTime.UtcNow,
                    EkleyenKullaniciId = Guid.TryParse(portalUserId, out var guid) ? guid : (Guid?)null
                };

                // Update installment
                inst.PaidAmount += paymentForThisInstallment;
                if (inst.PaidAmount >= inst.Amount)
                {
                    inst.Status = InstallmentStatus.Paid;
                    inst.PaidDate = DateTime.UtcNow;
                }
                else
                {
                    inst.Status = InstallmentStatus.PartiallyPaid;
                }

                // Update enrollment balance (since there is no direct balance properties on Enrollment other than computed, wait! 
                // Wait, does Enrollment have a PaidAmount property? Let's check: Yes, in our Enrollment entity we defined NetAmount, TotalAmount, and DiscountAmount. 
                // In our model we don't have a direct PaidAmount property because it can be calculated dynamically, but if the original model or our model has it, we should check it.
                // Wait! In our Enrollment.cs entity: we did NOT define a PaidAmount property because we can sum Payments dynamically, but wait!
                // Let's verify Enrollment.cs again:
                // `public decimal TotalAmount { get; set; }`
                // `public decimal DiscountAmount { get; set; }`
                // `public decimal NetAmount { get; set; }`
                // Yes, we didn't add a physical PaidAmount property in Enrollment.cs since it is computed in the DTO mapping! That is extremely clean!)

                _context.Payments.Add(payment);
                remainingPaymentAmount -= paymentForThisInstallment;
            }

            await _context.SaveChangesAsync();

            return new OnlinePaymentResultDto
            {
                Success = true,
                Message = "Ödeme başarıyla tahsil edildi.",
                TransactionId = posResult.TransactionId
            };
        }
    }
}
