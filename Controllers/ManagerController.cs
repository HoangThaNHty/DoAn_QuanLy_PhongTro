using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLPhongTro.Data;
using QLPhongTro.Helpers;
using QLPhongTro.Models.Entities;
using QLPhongTro.Models.ViewModels.Rooms;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace QLPhongTro.Controllers
{
    [Authorize]
    public class ManagerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ManagerController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return RedirectToAction("Login", "Account");

            var myRooms = _context.Rooms
                .Where(r => r.OwnerId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            return View(myRooms);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateRoomViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRoomViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null) return RedirectToAction("Login", "Account");

                if (model.Latitude == 0 || model.Longitude == 0)
                {
                    model.Latitude = 10.7769;
                    model.Longitude = 106.7009;
                }

                var room = new Room
                {
                    OwnerId = userId,
                    LandlordId = userId,
                    Title = model.Title,
                    Address = model.Address,
                    DistrictName = model.District,
                    BasePrice = model.BasePrice,
                    Description = model.Description,
                    Area = model.Area,
                    Latitude = model.Latitude,
                    Longitude = model.Longitude,
                    Status = "Available",
                    CreatedAt = DateTime.Now
                };

                _context.Rooms.Add(room);
                await _context.SaveChangesAsync();

                if (model.Images != null && model.Images.Count > 0)
                {
                    foreach (var file in model.Images)
                    {
                        if (file.Length > 0)
                        {
                            var path = await FileHelper.UploadFileAsync(file, _env.WebRootPath);
                            _context.RoomImages.Add(new RoomImage
                            {
                                RoomID = room.RoomID,
                                ImageUrl = path,
                                IsThumbnail = false
                            });
                        }
                    }
                    var firstImg = _context.RoomImages.Local.FirstOrDefault(x => x.RoomID == room.RoomID);
                    if (firstImg != null) firstImg.IsThumbnail = true;

                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = "Đăng phòng mới thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult EditRoom(int id)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var room = _context.Rooms.FirstOrDefault(r => r.RoomID == id && r.OwnerId == userId);

            if (room == null) return NotFound();

            return View(room);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRoom(Room room)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var existingRoom = _context.Rooms.FirstOrDefault(r => r.RoomID == room.RoomID && r.OwnerId == userId);

            if (existingRoom == null) return NotFound();

            ModelState.Remove("OwnerId");
            ModelState.Remove("Owner");

            if (!ModelState.IsValid) return View(room);

            existingRoom.Title = room.Title;
            existingRoom.Address = room.Address;
            existingRoom.DistrictName = room.DistrictName;
            existingRoom.Area = room.Area;
            existingRoom.BasePrice = room.BasePrice;
            existingRoom.Description = room.Description;

            if (room.Latitude != 0 && room.Longitude != 0)
            {
                existingRoom.Latitude = room.Latitude;
                existingRoom.Longitude = room.Longitude;
            }

            _context.Rooms.Update(existingRoom);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật phòng thành công!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var room = _context.Rooms.FirstOrDefault(r => r.RoomID == id && r.OwnerId == userId);

            if (room == null) return NotFound();

            return View(room);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var room = _context.Rooms.FirstOrDefault(r => r.RoomID == id && r.OwnerId == userId);

            if (room == null) return NotFound();

            var hasActiveContract = _context.RentalContracts.Any(c => c.RoomID == id && (c.Status == 1 || c.Status == 0));

            if (hasActiveContract)
            {
                TempData["Error"] = "Không thể xóa! Phòng này đang có người thuê hoặc đang chờ duyệt.";
                return RedirectToAction("Index");
            }

            _context.Rooms.Remove(room);
            _context.SaveChanges();

            TempData["Success"] = "Đã xóa phòng thành công!";
            return RedirectToAction("Index");
        }
    }
}