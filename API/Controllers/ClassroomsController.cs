using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.Classroom;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Personel")]
    public class ClassroomsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ClassroomsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("GetAllAsync")]
        public async Task<ActionResult<IEnumerable<ClassroomDto>>> GetAllAsync()
        {
            var classrooms = await _context.Classrooms
                .Include(c => c.Branch)
                .ToListAsync();
            return Ok(_mapper.Map<IEnumerable<ClassroomDto>>(classrooms));
        }

        [HttpGet("GetByIdAsync/{id}")]
        public async Task<ActionResult<ClassroomDto>> GetByIdAsync(Guid id)
        {
            var classroom = await _context.Classrooms
                .Include(c => c.Branch)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (classroom == null) return NotFound();
            return Ok(_mapper.Map<ClassroomDto>(classroom));
        }

        [HttpPost("AddAsync")]
        public async Task<ActionResult<ClassroomDto>> AddAsync(CreateClassroomDto dto)
        {
            var classroom = _mapper.Map<Classroom>(dto);
            classroom.EklemeTarihi = DateTime.Now;
            classroom.EkleyenKullaniciId = dto.EkleyenKullaniciId;
            
            _context.Classrooms.Add(classroom);
            await _context.SaveChangesAsync();

            if (classroom.BranchId.HasValue)
            {
                await _context.Entry(classroom).Reference(c => c.Branch).LoadAsync();
            }

            var result = _mapper.Map<ClassroomDto>(classroom);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, result);
        }

        [HttpPut("UpdateAsync")]
        public async Task<IActionResult> UpdateAsync(UpdateClassroomDto dto)
        {
            var classroom = await _context.Classrooms.FindAsync(dto.Id);
            if (classroom == null) return NotFound();

            _mapper.Map(dto, classroom);
            classroom.GuncellemeTarihi = DateTime.Now;
            classroom.GuncelleyenKullaniciId = dto.GuncelleyenKullaniciId;

            _context.Classrooms.Update(classroom);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("DeleteAsync/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var classroom = await _context.Classrooms.FindAsync(id);
            if (classroom == null) return NotFound();

            _context.Classrooms.Remove(classroom);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
