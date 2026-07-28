using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.LevelPrice;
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
    public class LevelPricesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public LevelPricesController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("GetAllAsync")]
        public async Task<ActionResult<IEnumerable<LevelPriceDto>>> GetAllAsync()
        {
            var prices = await _context.LevelPrices.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<LevelPriceDto>>(prices));
        }

        [HttpGet("GetByIdAsync/{id}")]
        public async Task<ActionResult<LevelPriceDto>> GetByIdAsync(Guid id)
        {
            var price = await _context.LevelPrices.FindAsync(id);
            if (price == null) return NotFound();
            return Ok(_mapper.Map<LevelPriceDto>(price));
        }

        [HttpPut("UpdateAsync")]
        public async Task<IActionResult> UpdateAsync(UpdateLevelPriceDto dto)
        {
            var price = await _context.LevelPrices.FindAsync(dto.Id);
            if (price == null) return NotFound();

            price.Price = dto.Price;
            price.GuncellemeTarihi = DateTime.Now;
            price.GuncelleyenKullaniciId = dto.GuncelleyenKullaniciId;

            _context.LevelPrices.Update(price);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("AddAsync")]
        public async Task<ActionResult<LevelPriceDto>> AddAsync(LevelPriceDto dto)
        {
            var exists = await _context.LevelPrices.AnyAsync(lp => lp.Level == (Domain.Enums.LanguageLevel)dto.Level);
            if (exists)
            {
                return BadRequest("Bu dil seviyesine ait bir ücret tanımı zaten mevcut.");
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? guidUserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null;

            var levelPrice = new LevelPrice
            {
                Level = (Domain.Enums.LanguageLevel)dto.Level,
                Price = dto.Price,
                EklemeTarihi = DateTime.UtcNow,
                EkleyenKullaniciId = guidUserId
            };

            _context.LevelPrices.Add(levelPrice);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<LevelPriceDto>(levelPrice);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, result);
        }

        [HttpDelete("DeleteAsync/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var levelPrice = await _context.LevelPrices.FindAsync(id);
            if (levelPrice == null) return NotFound();

            _context.LevelPrices.Remove(levelPrice);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
