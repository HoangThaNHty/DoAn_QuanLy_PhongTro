using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLPhongTro.Data;
using QLPhongTro.Models.Entities;
using QLPhongTro.Services.Interfaces;

namespace QLPhongTro.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;
        private readonly IRoomService _roomService;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger, IRoomService roomService)
        {
            _context = context;
            _logger = logger;
            _roomService = roomService;
        }

        public async Task<IActionResult> Index(string keyword, string district, decimal? minPrice, decimal? maxPrice)
        {
            try
            {
                //Lấy danh sách quận động từ DB để hiển thị lên Dropdown
                ViewBag.Districts = await _roomService.GetAllDistrictsAsync();

                // Logic lọc phòng
                var query = _context.Rooms
                    .Include(r => r.RoomImages)
                    .Include(r => r.Landlord)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    query = query.Where(r => r.Title.Contains(keyword) || r.Description.Contains(keyword));
                    ViewBag.Keyword = keyword;
                }

                if (!string.IsNullOrEmpty(district))
                {
                    query = query.Where(r => r.DistrictName.Contains(district));
                    ViewBag.District = district;
                }

                if (minPrice.HasValue)
                {
                    query = query.Where(r => r.BasePrice >= minPrice.Value);
                }

                if (maxPrice.HasValue)
                {
                    query = query.Where(r => r.BasePrice <= maxPrice.Value);
                    ViewBag.MaxPrice = maxPrice;
                }

                query = query.OrderByDescending(r => r.Status == "Available")
                             .ThenByDescending(r => r.CreatedAt);

                var rooms = await query.ToListAsync();
                return View(rooms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi tại HomeController.Index");
                return View(new List<Room>());
            }
        }

        public async Task<IActionResult> RoomDetail(int id)
        {
            var room = await _context.Rooms
                .Include(r => r.RoomImages)
                .Include(r => r.Landlord)
                .FirstOrDefaultAsync(r => r.RoomID == id);

            if (room == null) return NotFound();

            ViewBag.RelatedRooms = await _context.Rooms
                .Where(r => r.DistrictName == room.DistrictName && r.RoomID != id)
                .Take(3)
                .Include(r => r.RoomImages)
                .ToListAsync();

            return View(room);
        }

        public IActionResult MapDirections(string origin, string destination)
        {
            return View();
        }

        public IActionResult Privacy() => View();
        public IActionResult Error() => View();
    }
}