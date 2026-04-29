using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLPhongTro.Data;
using QLPhongTro.Helpers;
using QLPhongTro.Models.Entities;
using QLPhongTro.Models.ViewModels.Rooms;
using System.Security.Claims;

namespace QLPhongTro.Controllers
{
    [Authorize]
    public class RoomController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public RoomController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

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

                string ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var room = new Room
                {
                    OwnerId = ownerId!,
                    LandlordId = ownerId,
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
                    // Set ảnh đầu tiên làm thumbnail
                    var firstImg = _context.RoomImages.Local.FirstOrDefault(x => x.RoomID == room.RoomID);
                    if (firstImg != null)
                    {
                        firstImg.IsThumbnail = true;
                    }

                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = "Đăng tin phòng trọ thành công!";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi khi đăng tin: " + ex.Message);
                return View(model);
            }
        }
    }
}