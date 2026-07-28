using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.Parent;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Personel")]
    public class ParentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public ParentsController(AppDbContext context, IMapper mapper, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet("GetAllAsync")]
        public async Task<ActionResult<IEnumerable<ParentDto>>> GetAllAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            if (guidUserId == null) return Unauthorized();

            var parents = await _context.Parents
                .Include(p => p.StudentParents)
                    .ThenInclude(sp => sp.Student)
                .Where(p => p.EkleyenKullaniciId == guidUserId.Value || p.EkleyenKullaniciId == null)
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<ParentDto>>(parents));
        }

        [HttpGet("GetByIdAsync/{id}")]
        public async Task<ActionResult<ParentDto>> GetByIdAsync(Guid id)
        {
            var parent = await _context.Parents
                .Include(p => p.StudentParents)
                    .ThenInclude(sp => sp.Student)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (parent == null) return NotFound();
            return Ok(_mapper.Map<ParentDto>(parent));
        }

        [HttpGet("SearchAsync")]
        public async Task<ActionResult<IEnumerable<ParentDto>>> SearchAsync(string term)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            if (guidUserId == null) return Unauthorized();

            var parents = await _context.Parents
                .Include(p => p.StudentParents)
                    .ThenInclude(sp => sp.Student)
                .Where(p => (p.EkleyenKullaniciId == guidUserId.Value || p.EkleyenKullaniciId == null) && 
                            (p.Name.Contains(term) || (p.TcKimlikNo != null && p.TcKimlikNo.Contains(term)) || (p.Phone != null && p.Phone.Contains(term))))
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<ParentDto>>(parents));
        }

        [HttpPost("AddAsync")]
        public async Task<ActionResult<ParentDto>> AddAsync(CreateParentDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            // Check duplicate TC
            if (!string.IsNullOrEmpty(dto.TcKimlikNo))
            {
                var exists = await _context.Parents.AnyAsync(p => p.TcKimlikNo == dto.TcKimlikNo);
                if (exists)
                {
                    return BadRequest("Bu TC Kimlik Numarasına sahip başka bir veli zaten kayıtlı.");
                }
            }

            string? portalUserId = null;
            if (dto.CreatePortalAccount)
            {
                if (string.IsNullOrEmpty(dto.PortalUsername) || string.IsNullOrEmpty(dto.PortalPassword))
                {
                    return BadRequest("Portal kullanıcı adı ve şifresi zorunludur.");
                }

                var existingUser = await _userManager.FindByNameAsync(dto.PortalUsername);
                if (existingUser != null)
                {
                    return BadRequest("Bu portal kullanıcı adı sistemde zaten kayıtlı.");
                }

                if (!string.IsNullOrEmpty(dto.Email))
                {
                    var existingEmailUser = await _userManager.FindByEmailAsync(dto.Email);
                    if (existingEmailUser != null)
                    {
                        return BadRequest("Bu e-posta adresi ile kayıtlı başka bir kullanıcı zaten var.");
                    }
                }

                var user = new IdentityUser { UserName = dto.PortalUsername, Email = dto.Email };
                var createResult = await _userManager.CreateAsync(user, dto.PortalPassword);
                if (!createResult.Succeeded)
                {
                    return BadRequest(string.Join(", ", createResult.Errors.Select(e => e.Description)));
                }

                if (!await _roleManager.RoleExistsAsync("Parent"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Parent"));
                }
                await _userManager.AddToRoleAsync(user, "Parent");

                portalUserId = user.Id;
            }

            var parent = _mapper.Map<Parent>(dto);
            parent.EklemeTarihi = DateTime.UtcNow;
            parent.EkleyenKullaniciId = guidUserId;
            parent.PortalUserId = portalUserId;

            _context.Parents.Add(parent);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<ParentDto>(parent);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, result);
        }

        [HttpPut("UpdateAsync")]
        public async Task<IActionResult> UpdateAsync(UpdateParentDto dto)
        {
            var parent = await _context.Parents.FindAsync(dto.Id);
            if (parent == null) return NotFound();

            if (!string.IsNullOrEmpty(dto.TcKimlikNo) && dto.TcKimlikNo != parent.TcKimlikNo)
            {
                var exists = await _context.Parents.AnyAsync(p => p.TcKimlikNo == dto.TcKimlikNo && p.Id != dto.Id);
                if (exists)
                {
                    return BadRequest("Bu TC Kimlik Numarasına sahip başka bir veli zaten kayıtlı.");
                }
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            // Handle portal account modifications
            if (dto.DeletePortalAccount && !string.IsNullOrEmpty(parent.PortalUserId))
            {
                var user = await _userManager.FindByIdAsync(parent.PortalUserId);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }
                parent.PortalUserId = null;
            }
            else if (dto.CreatePortalAccount && string.IsNullOrEmpty(parent.PortalUserId))
            {
                if (string.IsNullOrEmpty(dto.PortalUsername) || string.IsNullOrEmpty(dto.PortalPassword))
                {
                    return BadRequest("Portal kullanıcı adı ve şifresi zorunludur.");
                }

                var existingUser = await _userManager.FindByNameAsync(dto.PortalUsername);
                if (existingUser != null)
                {
                    return BadRequest("Bu portal kullanıcı adı sistemde zaten kayıtlı.");
                }

                if (!string.IsNullOrEmpty(dto.Email))
                {
                    var existingEmailUser = await _userManager.FindByEmailAsync(dto.Email);
                    if (existingEmailUser != null)
                    {
                        return BadRequest("Bu e-posta adresi ile kayıtlı başka bir kullanıcı zaten var.");
                    }
                }

                var user = new IdentityUser { UserName = dto.PortalUsername, Email = dto.Email };
                var createResult = await _userManager.CreateAsync(user, dto.PortalPassword);
                if (!createResult.Succeeded)
                {
                    return BadRequest(string.Join(", ", createResult.Errors.Select(e => e.Description)));
                }

                if (!await _roleManager.RoleExistsAsync("Parent"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Parent"));
                }
                await _userManager.AddToRoleAsync(user, "Parent");

                parent.PortalUserId = user.Id;
            }
            else if (!string.IsNullOrEmpty(parent.PortalUserId) && !string.IsNullOrEmpty(dto.PortalPassword))
            {
                // Reset password if requested (we can do it if user provides a new password)
                var user = await _userManager.FindByIdAsync(parent.PortalUserId);
                if (user != null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var resetResult = await _userManager.ResetPasswordAsync(user, token, dto.PortalPassword);
                    if (!resetResult.Succeeded)
                    {
                        return BadRequest(string.Join(", ", resetResult.Errors.Select(e => e.Description)));
                    }
                }
            }

            _mapper.Map(dto, parent);
            parent.GuncellemeTarihi = DateTime.UtcNow;
            parent.GuncelleyenKullaniciId = guidUserId;

            _context.Parents.Update(parent);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("DeleteAsync/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var parent = await _context.Parents.FindAsync(id);
            if (parent == null) return NotFound();

            // Delete associated portal account
            if (!string.IsNullOrEmpty(parent.PortalUserId))
            {
                var user = await _userManager.FindByIdAsync(parent.PortalUserId);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }
            }

            _context.Parents.Remove(parent);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{parentId}/AssignStudentAsync")]
        public async Task<IActionResult> AssignStudentAsync(Guid parentId, AssignStudentDto dto)
        {
            var parent = await _context.Parents.FindAsync(parentId);
            if (parent == null) return NotFound("Veli bulunamadı.");

            var student = await _context.Students.FindAsync(dto.StudentId);
            if (student == null) return NotFound("Öğrenci bulunamadı.");

            // Check if already assigned
            var alreadyAssigned = await _context.StudentParents
                .AnyAsync(sp => sp.ParentId == parentId && sp.StudentId == dto.StudentId);

            if (alreadyAssigned)
            {
                return BadRequest("Bu öğrenci zaten bu veliye atanmış.");
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            var link = new StudentParent
            {
                ParentId = parentId,
                StudentId = dto.StudentId,
                RelationshipType = (Domain.Enums.RelationshipType)dto.RelationshipType,
                IsPrimaryContact = dto.IsPrimaryContact,
                IsFinancialResponsible = dto.IsFinancialResponsible,
                EklemeTarihi = DateTime.UtcNow,
                EkleyenKullaniciId = guidUserId
            };

            _context.StudentParents.Add(link);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{parentId}/RemoveStudentAsync/{studentId}")]
        public async Task<IActionResult> RemoveStudentAsync(Guid parentId, Guid studentId)
        {
            var link = await _context.StudentParents
                .FirstOrDefaultAsync(sp => sp.ParentId == parentId && sp.StudentId == studentId);

            if (link == null) return NotFound("Bağlantı bulunamadı.");

            _context.StudentParents.Remove(link);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
