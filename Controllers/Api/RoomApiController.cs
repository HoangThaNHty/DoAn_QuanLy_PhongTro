using Microsoft.AspNetCore.Mvc;
using QLPhongTro.Models.DTOs;
using QLPhongTro.Services.Interfaces;

namespace QLPhongTro.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomApiController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomApiController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // GET: api/roomapi
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _roomService.GetAvailableRoomsAsync();
            // Map Entity sang DTO để ẩn thông tin nhạy cảm
            var dtos = rooms.Select(r => new RoomDTO
            {
                RoomID = r.RoomID,
                Title = r.Title,
                Address = r.Address,
                Price = r.BasePrice,
                Area = (double?)r.Area, // Cast decimal to double for RoomDTO.Area
                ThumbnailUrl = r.RoomImages.FirstOrDefault(i => i.IsThumbnail)?.ImageUrl ?? r.RoomImages.FirstOrDefault()?.ImageUrl
            });
            return Ok(dtos);
        }

        // GET: api/roomapi/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room == null) return NotFound();
            return Ok(room); // Trong thực tế nên map sang RoomDetailDTO
        }
    }
}