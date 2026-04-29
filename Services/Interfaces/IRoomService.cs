using QLPhongTro.Models.Entities;

namespace QLPhongTro.Services.Interfaces
{
    public interface IRoomService
    {
        Task<List<Room>> GetAvailableRoomsAsync();
        Task<Room?> GetRoomByIdAsync(int id);
        Task<List<Room>> SearchRoomsAsync(string keyword, string district, decimal? maxPrice);

        Task<List<string>> GetAllDistrictsAsync();

        Task<List<Room>> GetAllRoomsAsync();

        Task<int> GetRoomCountAsync(bool availableOnly = false);
    }
}