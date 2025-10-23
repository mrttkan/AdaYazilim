using AdaYazilim.Data;
using AdaYazilim.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdaYazilim.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlbumlerController : ControllerBase
    {
        private readonly MuzikDbContext _context;

        public AlbumlerController(MuzikDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAlbumler()
        {
            var albumler = await _context.Albumler
                                         .Include(a => a.Sanatci)
                                         .Select(a => new AlbumListeDto
                                         {
                                             Id = a.Id,
                                             Ad = a.Ad,
                                             CikisTarihi = a.CikisTarihi,
                                             SanatciAdi = a.Sanatci.Ad
                                         })
                                         .ToListAsync();
            return Ok(albumler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAlbumById(int id)
        {
            var album = await _context.Albumler
                                      .Where(a => a.Id == id)
                                      .Include(a => a.Sanatci)
                                      .Select(a => new AlbumListeDto
                                      {
                                          Id = a.Id,
                                          Ad = a.Ad,
                                          CikisTarihi = a.CikisTarihi,
                                          SanatciAdi = a.Sanatci.Ad
                                      })
                                      .FirstOrDefaultAsync();

            if (album == null)
            {
                return NotFound();
            }
            return Ok(album);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAlbum(int id, [FromBody] Album albumGuncel)
        {
            if (id != albumGuncel.Id)
            {
                return BadRequest("ID uyuşmazlığı");
            }

            _context.Entry(albumGuncel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (!_context.Albumler.Any(a => a.Id == id))
                {
                    return NotFound();
                }
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlbum(int id)
        {
            var album = await _context.Albumler.FindAsync(id);
            if (album == null)
            {
                return NotFound();
            }

            _context.Albumler.Remove(album);
            await _context.SaveChangesAsync();
            return NoContent();
        }


        [HttpPost("{albumId}/sarkilar")]
        public async Task<IActionResult> CreateSarkiForAlbum(int albumId, [FromBody] AddSarkiToAlbumRequestDto sarkiRequest)
        {
            var album = await _context.Albumler.FindAsync(albumId);
            if (album == null)
            {
                return NotFound(new { Mesaj = "Şarkının ekleneceği albüm bulunamadı." });
            }

            var yeniSarki = new Sarki
            {
                Ad = sarkiRequest.Ad,
                AlbumId = albumId,
                SanatciId = album.SanatciId
            };

            _context.Sarkilar.Add(yeniSarki);
            await _context.SaveChangesAsync();

            return Created($"/api/sarkilar/{yeniSarki.Id}", yeniSarki);
        }
    }
}