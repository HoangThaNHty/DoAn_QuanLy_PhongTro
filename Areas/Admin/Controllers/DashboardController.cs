using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLPhongTro.Data;

namespace QLPhongTro.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới vào được
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Thống kê đơn giản
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalRooms = _context.Rooms.Count();
            ViewBag.TotalInvoices = _context.Invoices.Count();

            return View();
        }
    }
}