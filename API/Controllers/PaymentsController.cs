using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.Payment;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Personel")]
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public PaymentsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("GetAllAsync")]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAllAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            if (guidUserId == null) return Unauthorized();

            var payments = await _context.Payments
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Lesson)
                .Include(p => p.Parent)
                .Include(p => p.Installment)
                .Where(p => p.EkleyenKullaniciId == guidUserId.Value)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<PaymentDto>>(payments));
        }

        [HttpGet("GetByIdAsync/{id}")]
        public async Task<ActionResult<PaymentDto>> GetByIdAsync(Guid id)
        {
            var payment = await _context.Payments
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Lesson)
                .Include(p => p.Parent)
                .Include(p => p.Installment)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null) return NotFound();
            return Ok(_mapper.Map<PaymentDto>(payment));
        }

        [HttpPost("AddAsync")]
        public async Task<ActionResult<PaymentDto>> AddAsync(CreatePaymentDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            var enrollment = await _context.Enrollments.FindAsync(dto.EnrollmentId);
            if (enrollment == null) return BadRequest("Kayıt bulunamadı.");

            var parent = await _context.Parents.FindAsync(dto.ParentId);
            if (parent == null) return BadRequest("Veli bulunamadı.");

            if (dto.Amount <= 0) return BadRequest("Tutar 0'dan büyük olmalıdır.");

            var payment = _mapper.Map<Payment>(dto);
            payment.PaymentDate = DateTime.Now;
            payment.EklemeTarihi = DateTime.Now;
            payment.EkleyenKullaniciId = guidUserId;
            payment.Status = PaymentStatus.Completed;

            // Handle allocation
            if (dto.InstallmentId.HasValue && dto.InstallmentId.Value != Guid.Empty)
            {
                var installment = await _context.Installments.FindAsync(dto.InstallmentId.Value);
                if (installment == null) return BadRequest("Taksit bulunamadı.");

                decimal remaining = installment.Amount - installment.PaidAmount;
                if (dto.Amount > remaining + 0.01m)
                {
                    return BadRequest($"Ödeme tutarı ({dto.Amount:C2}) taksit kalan borcundan ({remaining:C2}) fazla olamaz.");
                }

                installment.PaidAmount += dto.Amount;
                if (installment.PaidAmount >= installment.Amount)
                {
                    installment.Status = InstallmentStatus.Paid;
                    installment.PaidDate = DateTime.Now;
                }
                else
                {
                    installment.Status = InstallmentStatus.PartiallyPaid;
                }

                _context.Installments.Update(installment);
            }
            else
            {
                // Auto-allocate to unpaid installments of the enrollment plan
                var installments = await _context.Installments
                    .Include(i => i.PaymentPlan)
                    .Where(i => i.PaymentPlan.EnrollmentId == dto.EnrollmentId && i.PaidAmount < i.Amount)
                    .OrderBy(i => i.DueDate)
                    .ToListAsync();

                if (!installments.Any())
                {
                    return BadRequest("Bu kayıt için ödenmemiş taksit bulunmamaktadır.");
                }

                decimal remainingPaymentAmount = dto.Amount;

                // Create a master payment and allocate parts
                foreach (var inst in installments)
                {
                    if (remainingPaymentAmount <= 0) break;

                    decimal installmentOwed = inst.Amount - inst.PaidAmount;
                    decimal paymentForThisInstallment = Math.Min(installmentOwed, remainingPaymentAmount);

                    if (paymentForThisInstallment <= 0) continue;

                    inst.PaidAmount += paymentForThisInstallment;
                    if (inst.PaidAmount >= inst.Amount)
                    {
                        inst.Status = InstallmentStatus.Paid;
                        inst.PaidDate = DateTime.Now;
                    }
                    else
                    {
                        inst.Status = InstallmentStatus.PartiallyPaid;
                    }

                    _context.Installments.Update(inst);
                    remainingPaymentAmount -= paymentForThisInstallment;
                }

                // If payment exceeds total remaining installments, reject or save general
                if (remainingPaymentAmount > 0.01m)
                {
                    return BadRequest($"Girilen tutar ödenmemiş taksitlerin toplam kalanından fazladır. Artan Tutar: {remainingPaymentAmount:C2}");
                }
            }

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            var resultDto = await _context.Payments
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Lesson)
                .Include(p => p.Parent)
                .Include(p => p.Installment)
                .FirstAsync(p => p.Id == payment.Id);

            return CreatedAtAction(nameof(GetByIdAsync), new { id = payment.Id }, _mapper.Map<PaymentDto>(resultDto));
        }

        [HttpDelete("DeleteAsync/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var payment = await _context.Payments
                .Include(p => p.Installment)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null) return NotFound();

            if (payment.Installment != null)
            {
                // Revert paid amount
                payment.Installment.PaidAmount -= payment.Amount;
                if (payment.Installment.PaidAmount <= 0)
                {
                    payment.Installment.PaidAmount = 0;
                    payment.Installment.Status = InstallmentStatus.Pending;
                    payment.Installment.PaidDate = null;
                }
                else
                {
                    payment.Installment.Status = InstallmentStatus.PartiallyPaid;
                }
                _context.Installments.Update(payment.Installment);
            }
            else
            {
                // If it was auto-allocated generally, revert from latest installments
                var installments = await _context.Installments
                    .Include(i => i.PaymentPlan)
                    .Where(i => i.PaymentPlan.EnrollmentId == payment.EnrollmentId)
                    .OrderByDescending(i => i.DueDate)
                    .ToListAsync();

                decimal amountToRevert = payment.Amount;
                foreach (var inst in installments)
                {
                    if (amountToRevert <= 0) break;

                    decimal paidOnThis = inst.PaidAmount;
                    decimal revertFromThis = Math.Min(paidOnThis, amountToRevert);

                    if (revertFromThis <= 0) continue;

                    inst.PaidAmount -= revertFromThis;
                    if (inst.PaidAmount <= 0)
                    {
                        inst.PaidAmount = 0;
                        inst.Status = InstallmentStatus.Pending;
                        inst.PaidDate = null;
                    }
                    else
                    {
                        inst.Status = InstallmentStatus.PartiallyPaid;
                    }
                    _context.Installments.Update(inst);
                    amountToRevert -= revertFromThis;
                }
            }

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
