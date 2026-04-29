using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLPhongTro.Services.Interfaces;

namespace QLPhongTro.Controllers.Admin
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        public ReportsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        public async Task<IActionResult> Index()
        {
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            ViewBag.Revenue = await _analyticsService.GetMonthlyRevenueAsync(currentMonth, currentYear);
            ViewBag.NewUsers = await _analyticsService.GetNewUserCountAsync(currentMonth, currentYear);

            return View();
        }
    }
}