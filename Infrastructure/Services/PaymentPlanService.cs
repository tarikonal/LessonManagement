using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.PaymentPlan;
using Domain.DTOs.Installment;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class PaymentPlanService : IPaymentPlanService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public PaymentPlanService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PaymentPlanDto> GetPlanByIdAsync(Guid id)
        {
            var plan = await _context.PaymentPlans
                .Include(p => p.Installments)
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Lesson)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null) return null;
            
            // Sort installments by number
            plan.Installments = plan.Installments.OrderBy(i => i.InstallmentNumber).ToList();

            return _mapper.Map<PaymentPlanDto>(plan);
        }

        public async Task<PaymentPlanDto> GetPlanByEnrollmentIdAsync(Guid enrollmentId)
        {
            var plan = await _context.PaymentPlans
                .Include(p => p.Installments)
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Lesson)
                .FirstOrDefaultAsync(p => p.EnrollmentId == enrollmentId);

            if (plan == null) return null;

            plan.Installments = plan.Installments.OrderBy(i => i.InstallmentNumber).ToList();

            return _mapper.Map<PaymentPlanDto>(plan);
        }

        public async Task<PaymentPlanDto> CreatePlanAsync(CreatePaymentPlanDto dto)
        {
            // Check if plan already exists for this enrollment
            var existingPlan = await _context.PaymentPlans.AnyAsync(p => p.EnrollmentId == dto.EnrollmentId);
            if (existingPlan)
            {
                throw new Exception("Bu kayıt için zaten bir ödeme planı oluşturulmuş.");
            }

            var enrollment = await _context.Enrollments.FindAsync(dto.EnrollmentId);
            if (enrollment == null)
            {
                throw new Exception("Kayıt bulunamadı.");
            }

            var plan = new PaymentPlan
            {
                EnrollmentId = dto.EnrollmentId,
                TotalAmount = enrollment.NetAmount,
                InstallmentCount = dto.InstallmentCount,
                PlanStartDate = dto.PlanStartDate,
                Status = PlanStatus.Active,
                EklemeTarihi = DateTime.UtcNow,
                EkleyenKullaniciId = dto.EkleyenKullaniciId
            };

            decimal remainingAmount = enrollment.NetAmount;
            int count = dto.InstallmentCount;
            var installments = new List<Installment>();
            DateTime currentDueDate = dto.PlanStartDate;

            // Handle Down Payment (Peşinat) if provided
            if (dto.DownPaymentAmount.HasValue && dto.DownPaymentAmount.Value > 0)
            {
                decimal downPayment = dto.DownPaymentAmount.Value;
                if (downPayment > remainingAmount)
                {
                    throw new Exception("Peşinat tutarı toplam tutardan büyük olamaz.");
                }

                var dpInstallment = new Installment
                {
                    InstallmentNumber = 1,
                    Amount = downPayment,
                    DueDate = dto.PlanStartDate,
                    PaidAmount = 0,
                    Status = InstallmentStatus.Pending,
                    EklemeTarihi = DateTime.UtcNow,
                    EkleyenKullaniciId = dto.EkleyenKullaniciId
                };

                installments.Add(dpInstallment);
                remainingAmount -= downPayment;
                count--;
            }

            // Generate remaining monthly installments
            if (count > 0 && remainingAmount > 0)
            {
                decimal baseAmount = Math.Round(remainingAmount / count, 2);
                decimal sumGenerated = 0;

                for (int i = 0; i < count; i++)
                {
                    // If it's the first installment of remaining, it starts on plan start date (or 1 month later if down payment occupied the start date)
                    // Let's increment currentDueDate by 1 month for subsequent installments
                    var installmentDueDate = installments.Count > 0 ? currentDueDate.AddMonths(i + 1) : currentDueDate.AddMonths(i);
                    
                    decimal amount = (i == count - 1) ? (remainingAmount - sumGenerated) : baseAmount; // Adjust last installment for rounding differences
                    sumGenerated += amount;

                    var inst = new Installment
                    {
                        InstallmentNumber = installments.Count + 1,
                        Amount = amount,
                        DueDate = installmentDueDate,
                        PaidAmount = 0,
                        Status = InstallmentStatus.Pending,
                        EklemeTarihi = DateTime.UtcNow,
                        EkleyenKullaniciId = dto.EkleyenKullaniciId
                    };

                    installments.Add(inst);
                }
            }

            plan.Installments = installments;
            _context.PaymentPlans.Add(plan);
            await _context.SaveChangesAsync();

            return await GetPlanByIdAsync(plan.Id);
        }

        public async Task<PaymentPlanDto> CreateCustomPlanAsync(CreateCustomPaymentPlanDto dto)
        {
            var existingPlan = await _context.PaymentPlans.AnyAsync(p => p.EnrollmentId == dto.EnrollmentId);
            if (existingPlan)
            {
                throw new Exception("Bu kayıt için zaten bir ödeme planı oluşturulmuş.");
            }

            var enrollment = await _context.Enrollments.FindAsync(dto.EnrollmentId);
            if (enrollment == null)
            {
                throw new Exception("Kayıt bulunamadı.");
            }

            decimal sum = dto.CustomInstallments.Sum(x => x.Amount);
            if (Math.Abs(sum - enrollment.NetAmount) > 0.05m)
            {
                throw new Exception($"Taksit toplamları ({sum:C2}) net kayıt tutarıyla ({enrollment.NetAmount:C2}) uyuşmuyor.");
            }

            var plan = new PaymentPlan
            {
                EnrollmentId = dto.EnrollmentId,
                TotalAmount = enrollment.NetAmount,
                InstallmentCount = dto.CustomInstallments.Count,
                PlanStartDate = dto.CustomInstallments.First().DueDate,
                Status = PlanStatus.Active,
                EklemeTarihi = DateTime.UtcNow,
                EkleyenKullaniciId = dto.EkleyenKullaniciId
            };

            var installments = new List<Installment>();
            for (int i = 0; i < dto.CustomInstallments.Count; i++)
            {
                var custom = dto.CustomInstallments[i];
                var inst = new Installment
                {
                    InstallmentNumber = i + 1,
                    Amount = custom.Amount,
                    DueDate = custom.DueDate,
                    PaidAmount = 0,
                    Status = InstallmentStatus.Pending,
                    EklemeTarihi = DateTime.UtcNow,
                    EkleyenKullaniciId = dto.EkleyenKullaniciId
                };
                installments.Add(inst);
            }

            plan.Installments = installments;
            _context.PaymentPlans.Add(plan);
            await _context.SaveChangesAsync();

            return await GetPlanByIdAsync(plan.Id);
        }

        public async Task<bool> DeletePlanAsync(Guid id)
        {
            var plan = await _context.PaymentPlans
                .Include(p => p.Installments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null) return false;

            // Check if any payments are already made
            if (plan.Installments.Any(i => i.PaidAmount > 0))
            {
                throw new Exception("Ödeme yapılmış olan taksit planları silinemez.");
            }

            _context.PaymentPlans.Remove(plan);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
