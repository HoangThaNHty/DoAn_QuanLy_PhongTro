using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace QLPhongTro.Hubs
{
    public class ChatHub : Hub
    {
        // Gửi tin nhắn cho tất cả mọi người (Global Chat)
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        // Gửi tin nhắn vào một nhóm cụ thể (Ví dụ: Chat riêng giữa chủ và khách)
        public async Task SendMessageToGroup(string groupName, string user, string message)
        {
            await Clients.Group(groupName).SendAsync("ReceiveMessage", user, message);
        }

        // Tham gia vào nhóm chat
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        // Rời khỏi nhóm chat
        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }
    }
}