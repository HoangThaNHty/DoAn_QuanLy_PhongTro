using Microsoft.EntityFrameworkCore;
using QLPhongTro.Data;
using QLPhongTro.Services.Interfaces;

namespace QLPhongTro.Services.Implementations
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly ApplicationDbContext _context;
        public AnalyticsService(ApplicationDbContext context) => _context = context;

        public async Task<decimal> GetMonthlyRevenueAsync(int month, int year)
        {
            // Tính tổng hóa đơn đã thanh toán ('Paid')
            return await _context.Invoices
                .Where(i => i.Month == month && i.Year == year && i.PaymentStatus == "Paid")
                .SumAsync(i => i.TotalAmount);
        }

        public async Task<int> GetNewUserCountAsync(int month, int year)
        {
            return await _context.Users
                .CountAsync(u => u.CreatedAt.Month == month && u.CreatedAt.Year == year);
        }
    }
}