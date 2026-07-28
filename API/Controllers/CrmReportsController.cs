using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Domain.DTOs.Reports;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Personel")]
    public class CrmReportsController : ControllerBase
    {
        private readonly IAgingReportService _agingService;

        public CrmReportsController(IAgingReportService agingService)
        {
            _agingService = agingService;
        }

        [HttpGet("GetAgingReportAsync")]
        public async Task<ActionResult<IEnumerable<AgingReportDto>>> GetAgingReportAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            if (guidUserId == null) return Unauthorized();

            var report = await _agingService.GetAgingReportAsync(guidUserId.Value);
            return Ok(report);
        }
    }
}
