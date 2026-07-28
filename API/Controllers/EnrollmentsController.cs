using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.Enrollment;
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
    public class EnrollmentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EnrollmentsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("GetAllAsync")]
        public async Task<ActionResult<IEnumerable<EnrollmentDto>>> GetAllAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            if (guidUserId == null) return Unauthorized();

            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Lesson)
                .Include(e => e.AcademicPeriod)
                .Include(e => e.PaymentPlan)
                .Include(e => e.Payments)
                .Where(e => e.EkleyenKullaniciId == guidUserId.Value)
                .OrderByDescending(e => e.EnrollmentDate)
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<EnrollmentDto>>(enrollments));
        }

        [HttpGet("GetByIdAsync/{id}")]
        public async Task<ActionResult<EnrollmentDto>> GetByIdAsync(Guid id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Lesson)
                .Include(e => e.AcademicPeriod)
                .Include(e => e.PaymentPlan)
                .Include(e => e.Payments)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null) return NotFound();
            return Ok(_mapper.Map<EnrollmentDto>(enrollment));
        }

        [HttpPost("AddAsync")]
        public async Task<ActionResult<EnrollmentDto>> AddAsync(CreateEnrollmentDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            var student = await _context.Students.FindAsync(dto.StudentId);
            if (student == null) return BadRequest("Öğrenci bulunamadı.");

            var lesson = await _context.Lessons.FindAsync(dto.LessonId);
            if (lesson == null) return BadRequest("Ders/Kurs bulunamadı.");

            var enrollment = _mapper.Map<Enrollment>(dto);
            enrollment.EnrollmentDate = DateTime.UtcNow;
            enrollment.EklemeTarihi = DateTime.UtcNow;
            enrollment.EkleyenKullaniciId = guidUserId;
            enrollment.NetAmount = dto.TotalAmount - dto.DiscountAmount;

            // Auto-generate Contract Number
            enrollment.ContractNumber = "CTR-" + DateTime.UtcNow.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            var result = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Lesson)
                .Include(e => e.AcademicPeriod)
                .FirstAsync(e => e.Id == enrollment.Id);

            var resultDto = _mapper.Map<EnrollmentDto>(result);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, resultDto);
        }

        [HttpPut("UpdateAsync")]
        public async Task<IActionResult> UpdateAsync(UpdateEnrollmentDto dto)
        {
            var enrollment = await _context.Enrollments.FindAsync(dto.Id);
            if (enrollment == null) return NotFound();

            // If a payment plan already exists, check if net amount changes
            var hasPlan = await _context.PaymentPlans.AnyAsync(p => p.EnrollmentId == dto.Id);
            decimal newNetAmount = dto.TotalAmount - dto.DiscountAmount;
            if (hasPlan && Math.Abs(enrollment.NetAmount - newNetAmount) > 0.01m)
            {
                return BadRequest("Zaten bir taksit planı oluşturulmuş olan kaydın tutarı değiştirilemez. Önce taksit planını siliniz.");
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            _mapper.Map(dto, enrollment);
            enrollment.NetAmount = newNetAmount;
            enrollment.GuncellemeTarihi = DateTime.UtcNow;
            enrollment.GuncelleyenKullaniciId = guidUserId;

            _context.Enrollments.Update(enrollment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("DeleteAsync/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.PaymentPlan)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null) return NotFound();

            if (enrollment.PaymentPlan != null)
            {
                return BadRequest("Bu kayda ait aktif bir ödeme planı var. Önce ödeme planını silmelisiniz.");
            }

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
