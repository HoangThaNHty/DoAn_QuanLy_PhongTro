namespace QLPhongTro.Services.Interfaces
{
    public interface INotificationService
    {
        // Hàm tạo và gửi thông báo (vừa lưu DB vừa bắn SignalR)
        Task CreateAndSendNotification(int userId, string message);
    }
}