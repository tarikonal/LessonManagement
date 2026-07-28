using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.Branch;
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
    public class BranchesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public BranchesController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("GetAllAsync")]
        public async Task<ActionResult<IEnumerable<BranchDto>>> GetAllAsync()
        {
            var branches = await _context.Branches.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<BranchDto>>(branches));
        }

        [HttpGet("GetByIdAsync/{id}")]
        public async Task<ActionResult<BranchDto>> GetByIdAsync(Guid id)
        {
            var branch = await _context.Branches.FindAsync(id);
            if (branch == null) return NotFound();
            return Ok(_mapper.Map<BranchDto>(branch));
        }

        [HttpPost("AddAsync")]
        public async Task<ActionResult<BranchDto>> AddAsync(CreateBranchDto dto)
        {
            var branch = _mapper.Map<Branch>(dto);
            branch.EklemeTarihi = DateTime.Now;
            branch.EkleyenKullaniciId = dto.EkleyenKullaniciId;
            
            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<BranchDto>(branch);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, result);
        }

        [HttpPut("UpdateAsync")]
        public async Task<IActionResult> UpdateAsync(UpdateBranchDto dto)
        {
            var branch = await _context.Branches.FindAsync(dto.Id);
            if (branch == null) return NotFound();

            _mapper.Map(dto, branch);
            branch.GuncellemeTarihi = DateTime.Now;
            branch.GuncelleyenKullaniciId = dto.GuncelleyenKullaniciId;

            _context.Branches.Update(branch);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("DeleteAsync/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var branch = await _context.Branches.FindAsync(id);
            if (branch == null) return NotFound();

            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
