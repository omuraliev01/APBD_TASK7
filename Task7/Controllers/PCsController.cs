using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task7.Data;
using Task7.Models;
using Task7.DTOs;

namespace Task7.Controllers
{
    [Route("api/[controller]")] 
    [ApiController]
    public class PCsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PCsController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/pcs
        [HttpGet]
        public async Task<IActionResult> GetAllPcs()
        {
            var pcs = await _context.PCs
                .Select(p => new PcResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Weight = p.Weight,
                    Warranty = p.Warranty,
                    CreatedAt = p.CreatedAt,
                    Stock = p.Stock
                })
                .ToListAsync();

            return Ok(pcs); // Returns 200 OK
        }

        // GET api/pcs/{id}/components
        [HttpGet("{id}/components")]
        public async Task<IActionResult> GetPcComponents(int id)
        {
            // First check if the PC even exists
            var pcExists = await _context.PCs.AnyAsync(p => p.Id == id);
            if (!pcExists)
                return NotFound($"PC with ID {id} not found."); // Returns 404

            var components = await _context.PCComponents
                .Include(pc => pc.Component) 
                .Where(pc => pc.PCId == id)
                .Select(pc => new PcComponentResponseDto
                {
                    ComponentCode = pc.ComponentCode,
                    Name = pc.Component.Name,
                    Amount = pc.Amount
                })
                .ToListAsync();

            return Ok(components); // Returns 200 OK
        }

        // POST api/pcs
        [HttpPost]
        public async Task<IActionResult> AddPc([FromBody] PcRequestDto request)
        {
            var newPc = new PC
            {
                Name = request.Name,
                Weight = request.Weight,
                Warranty = request.Warranty,
                CreatedAt = request.CreatedAt,
                Stock = request.Stock
            };

            _context.PCs.Add(newPc);
            await _context.SaveChangesAsync();

            var responseDto = new PcResponseDto
            {
                Id = newPc.Id,
                Name = newPc.Name,
                Weight = newPc.Weight,
                Warranty = newPc.Warranty,
                CreatedAt = newPc.CreatedAt,
                Stock = newPc.Stock
            };

            return CreatedAtAction(nameof(GetAllPcs), new { id = newPc.Id }, responseDto); // Returns 201 Created
        }

        // PUT api/pcs/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePc(int id, [FromBody] PcRequestDto request)
        {
            var pcToUpdate = await _context.PCs.FindAsync(id);
            if (pcToUpdate == null)
                return NotFound($"PC with ID {id} not found."); // Returns 404

            // Update the fields
            pcToUpdate.Name = request.Name;
            pcToUpdate.Weight = request.Weight;
            pcToUpdate.Warranty = request.Warranty;
            pcToUpdate.CreatedAt = request.CreatedAt;
            pcToUpdate.Stock = request.Stock;

            await _context.SaveChangesAsync();

            return Ok(pcToUpdate); // Returns 200 OK
        }

        // DELETE api/pcs/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePc(int id)
        {
            var pcToDelete = await _context.PCs.FindAsync(id);
            if (pcToDelete == null)
                return NotFound($"PC with ID {id} not found."); // Returns 404

            _context.PCs.Remove(pcToDelete);
            await _context.SaveChangesAsync();

            return NoContent(); // Returns 204 No Content
        }
    }
}