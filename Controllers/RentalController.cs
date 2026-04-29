using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLPhongTro.Data;
using QLPhongTro.Models.Entities;
using QLPhongTro.Models.ViewModels;
using System.Security.Claims;

namespace QLPhongTro.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RentalController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ----------------------------------------------------
        //  GỬI YÊU CẦU THUÊ PHÒNG 
        // ----------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestRent(int roomId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var room = await _context.Rooms.FindAsync(roomId);

                if (room == null)
                {
                    TempData["Error"] = "Phòng không tồn tại!";
                    return RedirectToAction("Index", "Home");
                }

                if (room.OwnerId == userId)
                {
                    TempData["Error"] = "Bạn không thể thuê phòng của chính mình!";
                    return RedirectToAction("RoomDetail", "Home", new { id = roomId });
                }

                if (room.Status != "Available")
                {
                    TempData["Error"] = "Rất tiếc, phòng này vừa có người đặt thuê!";
                    return RedirectToAction("RoomDetail", "Home", new { id = roomId });
                }

                var existingRequest = await _context.RentalContracts
                    .AnyAsync(c => c.RoomID == roomId && c.TenantGuid == userId && c.Status == 0);

                if (existingRequest)
                {
                    TempData["Error"] = "Bạn đã gửi yêu cầu thuê phòng này rồi, vui lòng chờ duyệt.";
                    return RedirectToAction("RoomDetail", "Home", new { id = roomId });
                }

                var contract = new RentalContract
                {
                    RoomID = roomId,
                    TenantGuid = userId!,
                    AgreedPrice = room.BasePrice,
                    Status = 0, // 0: Chờ duyệt
                    StartDate = DateTime.Now
                };

                _context.RentalContracts.Add(contract);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Gửi yêu cầu thành công! Chủ trọ sẽ liên hệ sớm.";
                return RedirectToAction("MyRentals");
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Có lỗi xảy ra, vui lòng thử lại.";
                return RedirectToAction("Index", "Home");
            }
        }

        // ----------------------------------------------------
        // PHÒNG NGƯỜI DÙNG ĐANG THUÊ
        // ----------------------------------------------------
        public async Task<IActionResult> MyRentals()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var list = await _context.RentalContracts
                .Include(c => c.Room)
                .Where(c => c.TenantGuid == userId)
                .ToListAsync();

            return View(list);
        }

        // ----------------------------------------------------
        // CHỦ TRỌ XEM DANH SÁCH NGƯỜI THUÊ
        // ----------------------------------------------------
        public async Task<IActionResult> ManageTenants()
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var list = await _context.RentalContracts
                .Include(c => c.Room)
                .Include(c => c.Tenant)
                .Where(c => c.Room.OwnerId == ownerId)
                .ToListAsync();

            return View(list);
        }

        // ----------------------------------------------------
        // CHỦ TRỌ PHÊ DUYỆT YÊU CẦU THUÊ
        // ----------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int contractId)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var contract = await _context.RentalContracts
                .Include(c => c.Room)
                .FirstOrDefaultAsync(c => c.ContractID == contractId);

            if (contract == null)
                return RedirectToAction("ManageTenants");

            if (contract.Room.OwnerId != ownerId)
            {
                TempData["Error"] = "Bạn không có quyền duyệt hợp đồng này!";
                return RedirectToAction("ManageTenants");
            }

            contract.Status = 1; // 1: Đang thuê (Đã duyệt)
            contract.Room.Status = "Rented"; // Cập nhật trạng thái phòng thành Đã thuê

            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã duyệt yêu cầu thuê thành công!";

            return RedirectToAction("ManageTenants");
        }

        // ----------------------------------------------------
        // HIỂN THỊ HÓA ĐƠN NGƯỜI DÙNG
        // ----------------------------------------------------
        public async Task<IActionResult> MyBills()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var bills = await _context.Invoices
                .Include(i => i.Room)
                .Where(i => i.TenantGuid == userId)
                .OrderByDescending(i => i.CreatedDate)
                .ToListAsync();

            return View(bills);
        }

        // ----------------------------------------------------
        //  TẠO HÓA ĐƠN - GET 
        // ----------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> CreateBill(int contractId)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var contract = await _context.RentalContracts
                .Include(c => c.Room)
                .Include(c => c.Tenant)
                .FirstOrDefaultAsync(c => c.ContractID == contractId);

            if (contract == null) return NotFound();

            // Check quyền sở hữu
            if (contract.Room.OwnerId != ownerId) return Forbid();

            // Mapping dữ liệu sang BillViewModel
            var model = new BillViewModel
            {
                ContractId = contract.ContractID,
                RoomId = contract.RoomID,
                RoomName = contract.Room.Title,
                Address = contract.Room.Address,
                Price = contract.AgreedPrice,
                UserId = contract.TenantGuid,
                CustomerName = contract.Tenant.FullName ?? "Chưa cập nhật",
                CustomerEmail = contract.Tenant.Email ?? "Chưa cập nhật",
                CustomerPhone = contract.Tenant.PhoneNumber ?? "Chưa cập nhật",
                Note = $"Thu tiền phòng tháng {DateTime.Now.Month}/{DateTime.Now.Year}"
            };

            return View(model);
        }

        // ----------------------------------------------------
        //  XÁC NHẬN TẠO HÓA ĐƠN - POST
        // ----------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmBill(BillViewModel model)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (model.Price < 0)
            {
                TempData["Error"] = "Số tiền thanh toán không được nhỏ hơn 0!";
                return RedirectToAction("CreateBill", new { contractId = model.ContractId });
            }

            var contract = await _context.RentalContracts
                .Include(r => r.Room)
                .Include(r => r.Tenant)
                .FirstOrDefaultAsync(r => r.ContractID == model.ContractId);

            if (contract == null) return NotFound();

            // Check quyền
            if (contract.Room.OwnerId != currentUserId)
            {
                TempData["Error"] = "Bạn không có quyền tạo hóa đơn này!";
                return RedirectToAction("ManageTenants");
            }

            var invoice = new Invoice
            {
                RoomID = contract.RoomID,
                TenantGuid = contract.TenantGuid,
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year,
                RoomCharge = model.Price,
                ServiceCharge = 0,
                TotalAmount = model.Price,
                Amount = model.Price,
                PaymentStatus = "Unpaid",
                CreatedDate = DateTime.Now,
                Note = model.Note
            };

            try
            {
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Hóa đơn đã tạo thành công!";
                return RedirectToAction("ManageTenants");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi lưu hóa đơn: " + ex.Message;
                return RedirectToAction("CreateBill", new { contractId = model.ContractId });
            }
        }
    }
}