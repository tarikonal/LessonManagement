using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.Installment;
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
    public class InstallmentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public InstallmentsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("GetOverdueAsync")]
        public async Task<ActionResult<IEnumerable<InstallmentDto>>> GetOverdueAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            if (guidUserId == null) return Unauthorized();

            var today = DateTime.Today;
            var installments = await _context.Installments
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Student)
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Lesson)
                .Where(i => i.PaymentPlan.EkleyenKullaniciId == guidUserId.Value && 
                            i.DueDate.Date < today && 
                            i.PaidAmount < i.Amount)
                .OrderBy(i => i.DueDate)
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<InstallmentDto>>(installments));
        }

        [HttpGet("GetUpcomingAsync/{days}")]
        public async Task<ActionResult<IEnumerable<InstallmentDto>>> GetUpcomingAsync(int days)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            if (guidUserId == null) return Unauthorized();

            var today = DateTime.Today;
            var targetDate = today.AddDays(days);

            var installments = await _context.Installments
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Student)
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Lesson)
                .Where(i => i.PaymentPlan.EkleyenKullaniciId == guidUserId.Value && 
                            i.DueDate.Date >= today && 
                            i.DueDate.Date <= targetDate && 
                            i.PaidAmount < i.Amount)
                .OrderBy(i => i.DueDate)
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<InstallmentDto>>(installments));
        }

        [HttpGet("GetByPlanAsync/{planId}")]
        public async Task<ActionResult<IEnumerable<InstallmentDto>>> GetByPlanAsync(Guid planId)
        {
            var installments = await _context.Installments
                .Where(i => i.PaymentPlanId == planId)
                .OrderBy(i => i.InstallmentNumber)
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<InstallmentDto>>(installments));
        }

        [HttpPut("UpdateAsync")]
        public async Task<IActionResult> UpdateAsync(UpdateInstallmentDto dto)
        {
            var installment = await _context.Installments
                .Include(i => i.PaymentPlan)
                .FirstOrDefaultAsync(i => i.Id == dto.Id);

            if (installment == null) return NotFound();
            if (installment.PaidAmount > 0)
            {
                return BadRequest("Ödeme yapılmış taksitlerin tutarı veya tarihi değiştirilemez.");
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            installment.Amount = dto.Amount;
            installment.DueDate = dto.DueDate;
            installment.GuncellemeTarihi = DateTime.Now;
            installment.GuncelleyenKullaniciId = guidUserId;

            // Recalculate total amount on payment plan to ensure it's still matching
            _context.Installments.Update(installment);
            await _context.SaveChangesAsync();

            // Check if plan's total matches installments sum after edit
            var plan = await _context.PaymentPlans
                .Include(p => p.Installments)
                .FirstAsync(p => p.Id == installment.PaymentPlanId);
            
            plan.TotalAmount = plan.Installments.Sum(i => i.Amount);
            _context.PaymentPlans.Update(plan);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
