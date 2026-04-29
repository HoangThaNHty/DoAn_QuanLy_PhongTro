using Microsoft.AspNetCore.Mvc;
using QLPhongTro.Services.Interfaces;

namespace QLPhongTro.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class MapsApiController : ControllerBase
    {
        private readonly IMapService _mapService;

        public MapsApiController(IMapService mapService)
        {
            _mapService = mapService;
        }

        [HttpGet("directions")]
        public async Task<IActionResult> GetDirections(string origin, string destination)
        {
            if (string.IsNullOrEmpty(origin) || string.IsNullOrEmpty(destination))
                return BadRequest(new { message = "Thiếu điểm đi hoặc đến" });

            // Gọi Service để lấy JSON từ Google
            var result = await _mapService.GetDirectionsAsync(origin, destination);
            return Content(result, "application/json");
        }
    }
}