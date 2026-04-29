using Microsoft.AspNetCore.Mvc;
using QLPhongTro.Services.Interfaces;

namespace QLPhongTro.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecommendationApiController : ControllerBase
    {
        private readonly IRecommendationService _recService;

        public RecommendationApiController(IRecommendationService recService)
        {
            _recService = recService;
        }

        [HttpGet("suggest/{roomId}")]
        public async Task<IActionResult> GetSuggestions(int roomId)
        {
            var rooms = await _recService.GetRecommendedRoomsAsync(roomId);
            if (rooms == null || rooms.Count == 0) return NotFound("Không có gợi ý phù hợp");
            return Ok(rooms);
        }
    }
}