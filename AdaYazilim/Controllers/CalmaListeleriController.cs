using AdaYazilim.Data;
using AdaYazilim.Interfaces;
using AdaYazilim.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdaYazilim.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalmaListeleriController : ControllerBase
    {
        private readonly MuzikDbContext _context;
        private readonly ICalmaListesiService _calmaListesiService;

        public CalmaListeleriController(MuzikDbContext context, ICalmaListesiService calmaListesiService) 
        {
            _context = context;
            _calmaListesiService = calmaListesiService; 
        }

        [HttpPost]
        public async Task<IActionResult> CreateCalmaListesi([FromBody] CalmaListesiCreateDto listeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var yeniListe = new CalmaListesi { Ad = listeDto.Ad };

            _context.CalmaListeleri.Add(yeniListe);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCalmaListesiById), new { id = yeniListe.Id }, yeniListe);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCalmaListesiById(int id)
        {
            var listeDetay = await _context.CalmaListeleri
               .Where(cl => cl.Id == id)
               .Include(cl => cl.CalmaListesiSarkilari)
               .ThenInclude(cls => cls.Sarki)
               .Select(cl => new CalmaListesiDetayDto
               {
                   Id = cl.Id,
                   Ad = cl.Ad,
                   Sarkilar = cl.CalmaListesiSarkilari
                                .Select(cls => new SarkiDetayDto
                                {
                                    Id = cls.Sarki.Id,
                                    Ad = cls.Sarki.Ad
                                }).ToList()
               })
               .FirstOrDefaultAsync();

            if (listeDetay == null)
            {
                return NotFound();
            }

            return Ok(listeDetay);
        }

        [HttpPost("{listeId}/sarkilar")]
        public async Task<IActionResult> AddSarkiToPlaylist(int listeId, [FromBody] AddSarkiRequestDto request)
        {
            var liste = await _context.CalmaListeleri.FindAsync(listeId);
            if (liste == null)
            {
                return NotFound(new { Mesaj = "Çalma listesi bulunamadı." });
            }

            var sarki = await _context.Sarkilar.FindAsync(request.SarkiId);
            if (sarki == null)
            {
                return NotFound(new { Mesaj = "Eklenecek şarkı bulunamadı." });
            }

            var iliskiZatenVar = await _context.CalmaListesiSarkilari
                .AnyAsync(cls => cls.CalmaListesiId == listeId && cls.SarkiId == request.SarkiId);

            if (iliskiZatenVar)
            {
                return Conflict(new { Mesaj = "Bu şarkı zaten listede mevcut." });
            }

            var yeniIliski = new CalmaListesiSarkisi
            {
                CalmaListesiId = listeId,
                SarkiId = request.SarkiId
            };

            _context.CalmaListesiSarkilari.Add(yeniIliski);
            await _context.SaveChangesAsync();

            return Ok(new { Mesaj = "Şarkı listeye başarıyla eklendi." });
        }

        
        [HttpPost("CalmaListesiOlustur")]
        public async Task<IActionResult> GenerateRandomPlaylist([FromBody] CreateRandomPlaylistRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var newListId = await _calmaListesiService.CreatePlaylistWithRandomSongsAsync(request.SarkiAdet, request.Ad);
                return CreatedAtAction(nameof(GetCalmaListesiById), new { id = newListId }, new { YeniListeId = newListId });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mesaj = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Mesaj = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mesaj = "Beklenmedik bir hata oluştu.", Detay = ex.Message });
            }
        }

        [HttpPut("CalmaListesiYenile")] 
        public async Task<IActionResult> YenileCalmaListesi([FromBody] CalmaListesiYenileRequestDto request) 
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _calmaListesiService.YenilePlaylistWithRandomSongsAsync(request.CalmaListesiId, request.YeniSarkiAdet);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mesaj = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Mesaj = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Mesaj = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mesaj = "Beklenmedik bir hata oluştu.", Detay = ex.Message });
            }
        }

    }
}