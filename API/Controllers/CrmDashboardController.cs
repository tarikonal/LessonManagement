using System;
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
    public class CrmDashboardController : ControllerBase
    {
        private readonly ICrmDashboardService _dashboardService;

        public CrmDashboardController(ICrmDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("GetStatsAsync")]
        public async Task<ActionResult<CrmDashboardDto>> GetStatsAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            if (guidUserId == null) return Unauthorized();

            var stats = await _dashboardService.GetDashboardStatsAsync(guidUserId.Value);
            return Ok(stats);
        }
    }
}
