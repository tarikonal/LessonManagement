using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.AcademicPeriod;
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
    public class AcademicPeriodsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AcademicPeriodsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("GetAllAsync")]
        public async Task<ActionResult<IEnumerable<AcademicPeriodDto>>> GetAllAsync()
        {
            var periods = await _context.AcademicPeriods.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<AcademicPeriodDto>>(periods));
        }

        [HttpGet("GetByIdAsync/{id}")]
        public async Task<ActionResult<AcademicPeriodDto>> GetByIdAsync(Guid id)
        {
            var period = await _context.AcademicPeriods.FindAsync(id);
            if (period == null) return NotFound();
            return Ok(_mapper.Map<AcademicPeriodDto>(period));
        }

        [HttpPost("AddAsync")]
        public async Task<ActionResult<AcademicPeriodDto>> AddAsync(CreateAcademicPeriodDto dto)
        {
            var period = _mapper.Map<AcademicPeriod>(dto);
            period.EklemeTarihi = DateTime.Now;
            period.EkleyenKullaniciId = dto.EkleyenKullaniciId;

            _context.AcademicPeriods.Add(period);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<AcademicPeriodDto>(period);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, result);
        }

        [HttpPut("UpdateAsync")]
        public async Task<IActionResult> UpdateAsync(UpdateAcademicPeriodDto dto)
        {
            var period = await _context.AcademicPeriods.FindAsync(dto.Id);
            if (period == null) return NotFound();

            _mapper.Map(dto, period);
            period.GuncellemeTarihi = DateTime.Now;
            period.GuncelleyenKullaniciId = dto.GuncelleyenKullaniciId;

            _context.AcademicPeriods.Update(period);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("DeleteAsync/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var period = await _context.AcademicPeriods.FindAsync(id);
            if (period == null) return NotFound();

            _context.AcademicPeriods.Remove(period);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
