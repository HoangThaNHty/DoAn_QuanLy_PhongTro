namespace QLPhongTro.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalRooms { get; set; }
        public int TotalUsers { get; set; }
        public int TotalInvoices { get; set; }
        public decimal TotalRevenue { get; set; } // Tổng doanh thu dự kiến
        public List<string> RecentActivities { get; set; } = new List<string>();
    }
}