using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Domain.DTOs.PaymentPlan;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Personel")]
    public class PaymentPlansController : ControllerBase
    {
        private readonly IPaymentPlanService _planService;

        public PaymentPlansController(IPaymentPlanService planService)
        {
            _planService = planService;
        }

        [HttpGet("GetByIdAsync/{id}")]
        public async Task<ActionResult<PaymentPlanDto>> GetByIdAsync(Guid id)
        {
            var plan = await _planService.GetPlanByIdAsync(id);
            if (plan == null) return NotFound();
            return Ok(plan);
        }

        [HttpGet("GetByEnrollmentIdAsync/{enrollmentId}")]
        public async Task<ActionResult<PaymentPlanDto>> GetByEnrollmentIdAsync(Guid enrollmentId)
        {
            var plan = await _planService.GetPlanByEnrollmentIdAsync(enrollmentId);
            if (plan == null) return NotFound();
            return Ok(plan);
        }

        [HttpPost("AddAsync")]
        public async Task<ActionResult<PaymentPlanDto>> AddAsync(CreatePaymentPlanDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            dto.EkleyenKullaniciId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            try
            {
                var result = await _planService.CreatePlanAsync(dto);
                return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("AddCustomAsync")]
        public async Task<ActionResult<PaymentPlanDto>> AddCustomAsync(CreateCustomPaymentPlanDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            dto.EkleyenKullaniciId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            try
            {
                var result = await _planService.CreateCustomPlanAsync(dto);
                return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("DeleteAsync/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var result = await _planService.DeletePlanAsync(id);
                if (!result) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
