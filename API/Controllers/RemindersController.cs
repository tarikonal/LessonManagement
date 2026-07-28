using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Personel")]
    public class RemindersController : ControllerBase
    {
        private readonly IReminderService _reminderService;

        public RemindersController(IReminderService reminderService)
        {
            _reminderService = reminderService;
        }

        [HttpPost("SendOverdueRemindersAsync")]
        public async Task<IActionResult> SendOverdueRemindersAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            if (guidUserId == null) return Unauthorized();

            try
            {
                int count = await _reminderService.SendOverdueRemindersAsync(guidUserId.Value);
                return Ok(new { Message = $"{count} adet gecikmiş taksit bildirim kaydı oluşturuldu." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
