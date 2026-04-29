using QLPhongTro.Models.Entities;

namespace QLPhongTro.Services.Interfaces
{
    public interface IRecommendationService
    {
        // Đổi tên hàm cho khớp với Service
        Task<List<Room>> GetRecommendedRoomsAsync(int roomId);
    }
}