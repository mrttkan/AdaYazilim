using AdaYazilim.Interfaces;
using AdaYazilim.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdaYazilim.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SanatcilarController : ControllerBase
    {
        private readonly ISanatciService _sanatciService;

        public SanatcilarController(ISanatciService sanatciService)
        {
            _sanatciService = sanatciService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSanatci([FromBody] Sanatci sanatciRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var yeniSanatciDto = await _sanatciService.CreateSanatciAsync(sanatciRequest);
            return CreatedAtAction(nameof(GetSanatciById), new { id = yeniSanatciDto.Id }, yeniSanatciDto);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSanatcilar()
        {
            var sanatcilar = await _sanatciService.GetAllSanatcilarAsync();
            return Ok(sanatcilar);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSanatciById(int id)
        {
            var sanatciDto = await _sanatciService.GetSanatciDetayByIdAsync(id);
            if (sanatciDto == null)
            {
                return NotFound();
            }
            return Ok(sanatciDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSanatci(int id, [FromBody] Sanatci sanatciGuncel)
        {
            var basarili = await _sanatciService.UpdateSanatciAsync(id, sanatciGuncel);
            if (!basarili)
            {
                return BadRequest("ID uyuşmazlığı veya kaynak bulunamadı.");
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSanatci(int id)
        {
            var basarili = await _sanatciService.DeleteSanatciAsync(id);
            if (!basarili)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPost("SanatciEkle")]
        public async Task<IActionResult> GenerateSanatci([FromBody] GenerateSanatciRequest request)
        {
            if (request.AlbumAdet <= 0)
            {
                return BadRequest(new { Mesaj = "Album adedi 0'dan büyük olmalıdır." });
            }

            var newId = await _sanatciService.CreateRandomSanatciAsync(request.AlbumAdet);
            return CreatedAtAction(nameof(GetSanatciById), new { id = newId }, new { YeniSanatciId = newId });
        }

        [HttpPost("{sanatciId}/albumler")]
        public async Task<IActionResult> CreateAlbumForSanatci(int sanatciId, [FromBody] AlbumCreateDto albumDto)
        {
            var yeniAlbum = await _sanatciService.CreateAlbumForSanatciAsync(sanatciId, albumDto);
            if (yeniAlbum == null)
            {
                return NotFound(new { Mesaj = "Albümün ekleneceği sanatçı bulunamadı." });
            }
            return Created(new Uri($"/api/albumler/{yeniAlbum.Id}", UriKind.Relative), yeniAlbum);
        }

        [HttpGet("{sanatciId}/albumler")]
        public async Task<IActionResult> GetAlbumlerBySanatci(int sanatciId)
        {
            var (sanatciVarMi, albumler) = await _sanatciService.GetAlbumlerBySanatciAsync(sanatciId);
            if (!sanatciVarMi)
            {
                return NotFound(new { Mesaj = "Sanatçı bulunamadı." });
            }
            return Ok(albumler);
        }

        [HttpGet("SanatciBazliIstatistikAl")]
        public async Task<IActionResult> GetSanatciIstatistik()
        {
            var istatistikler = await _sanatciService.GetSanatciIstatistikAsync();
            return Ok(istatistikler);
        }
    }
}