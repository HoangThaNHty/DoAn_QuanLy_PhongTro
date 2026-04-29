using Microsoft.EntityFrameworkCore;
using QLPhongTro.Data;
using QLPhongTro.Models.Entities;
using QLPhongTro.Services.Interfaces;

namespace QLPhongTro.Services.Implementations
{
    public class RecommendationService : IRecommendationService
    {
        private readonly ApplicationDbContext _context;

        public RecommendationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Room>> GetRecommendedRoomsAsync(int roomId)
        {
            // 1. Lấy thông tin phòng hiện tại
            var currentRoom = await _context.Rooms.FindAsync(roomId);
            if (currentRoom == null) return new List<Room>();

            // 2. Tìm các phòng khác cùng Quận và đang Trống
            var recommendations = await _context.Rooms
                .Include(r => r.RoomImages)
                .Where(r => r.RoomID != roomId // Không lấy chính nó
                            && r.DistrictName == currentRoom.DistrictName // Cùng quận
                            && r.Status == "Available") // Còn trống
                .OrderByDescending(r => r.CreatedAt)
                .Take(4) // Lấy 4 phòng mới nhất
                .ToListAsync();

            return recommendations;
        }
    }
}