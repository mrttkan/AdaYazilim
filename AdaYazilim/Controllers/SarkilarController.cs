using AdaYazilim.Data;
using AdaYazilim.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdaYazilim.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SarkilarController : ControllerBase
    {
        private readonly MuzikDbContext _context;

        public SarkilarController(MuzikDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSarkilar()
        {
            var sarkilar = await _context.Sarkilar
                .Include(s => s.Album)
                .Include(s => s.Sanatci)
                .Select(s => new SarkiListeDto
                {
                    Id = s.Id,
                    Ad = s.Ad,
                    AlbumAdi = s.Album.Ad,
                    SanatciAdi = s.Sanatci.Ad
                })
                .ToListAsync();

            return Ok(sarkilar);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSarkiById(int id)
        {
            var sarki = await _context.Sarkilar
                .Where(s => s.Id == id)
                .Include(s => s.Album)
                .Include(s => s.Sanatci)
                .Select(s => new SarkiListeDto
                {
                    Id = s.Id,
                    Ad = s.Ad,
                    AlbumAdi = s.Album.Ad,
                    SanatciAdi = s.Sanatci.Ad
                })
                .FirstOrDefaultAsync();

            if (sarki == null)
            {
                return NotFound();
            }
            return Ok(sarki);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSarki(int id, [FromBody] UpdateSarkiRequestDto sarkiGuncel)
        {
            var sarki = await _context.Sarkilar.FindAsync(id);
            if (sarki == null)
            {
                return NotFound();
            }

            sarki.Ad = sarkiGuncel.Ad;

            _context.Entry(sarki).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSarki(int id)
        {
            var sarki = await _context.Sarkilar.FindAsync(id);
            if (sarki == null)
            {
                return NotFound();
            }

            _context.Sarkilar.Remove(sarki);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}