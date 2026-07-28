using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Domain.DTOs.Parent;
using Domain.DTOs.Payment;
using Domain.DTOs.Installment;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ParentPortalController : ControllerBase
    {
        private readonly IParentPortalService _portalService;

        public ParentPortalController(IParentPortalService portalService)
        {
            _portalService = portalService;
        }

        [HttpGet("ProfileAsync")]
        public async Task<ActionResult<ParentDto>> ProfileAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var profile = await _portalService.GetParentProfileAsync(userId);
                return Ok(profile);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("MyChildrenAsync")]
        public async Task<ActionResult<IEnumerable<ParentStudentDto>>> MyChildrenAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var children = await _portalService.GetMyChildrenAsync(userId);
                return Ok(children);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("MyPaymentsAsync")]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> MyPaymentsAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var payments = await _portalService.GetMyPaymentsAsync(userId);
                return Ok(payments);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("MyInstallmentsAsync")]
        public async Task<ActionResult<IEnumerable<InstallmentDto>>> MyInstallmentsAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var installments = await _portalService.GetMyInstallmentsAsync(userId);
                return Ok(installments);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("PayOnlineAsync")]
        public async Task<ActionResult<OnlinePaymentResultDto>> PayOnlineAsync(ProcessOnlinePaymentDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var result = await _portalService.PayInstallmentsOnlineAsync(userId, dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
