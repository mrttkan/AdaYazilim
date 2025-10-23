using Microsoft.AspNetCore.Mvc;

namespace AdaYazilim.Controllers
{
    public class SumRequest
    {
        public int A { get; set; }
        public int B { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")] 
    public class TestController : ControllerBase
    {
        [HttpPost("sum")]
        public IActionResult Sum([FromBody] SumRequest request)
        {
            if (request == null)
            {
                return BadRequest("Geçersiz istek.");
            }

            var sonuc = request.A + request.B;

            return Ok(new { Result = sonuc });
        }
    }
}