using Microsoft.AspNetCore.SignalR;
using QLPhongTro.Data;
using QLPhongTro.Hubs;
using QLPhongTro.Models.Entities;
using QLPhongTro.Services.Interfaces;

namespace QLPhongTro.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(ApplicationDbContext context, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task CreateAndSendNotification(int userId, string message)
        {
            // 1. Lưu vào Database
            var noti = new Notification
            {
                UserId = userId,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            _context.Notifications.Add(noti);
            await _context.SaveChangesAsync();

            // 2. Gửi thông báo Realtime
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", message);
        }
    }
}