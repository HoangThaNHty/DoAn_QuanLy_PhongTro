namespace QLPhongTro.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task<decimal> GetMonthlyRevenueAsync(int month, int year);
        Task<int> GetNewUserCountAsync(int month, int year);
    }
}