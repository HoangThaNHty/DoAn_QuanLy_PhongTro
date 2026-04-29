using Microsoft.AspNetCore.SignalR;

namespace QLPhongTro.Hubs
{
    public class NotificationHub : Hub
    {
        // Gửi thông báo tới tất cả client
        public async Task SendNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }
    }
}