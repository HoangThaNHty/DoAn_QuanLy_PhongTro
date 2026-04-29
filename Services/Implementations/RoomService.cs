using Microsoft.EntityFrameworkCore;
using QLPhongTro.Data;
using QLPhongTro.Models.Entities;
using QLPhongTro.Services.Interfaces;

namespace QLPhongTro.Services.Implementations
{
    public class RoomService : IRoomService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RoomService> _logger;

        public RoomService(ApplicationDbContext context, ILogger<RoomService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Room>> GetAvailableRoomsAsync()
        {
            try
            {
                return await _context.Rooms
                    .Include(r => r.RoomImages)
                    .Include(r => r.Landlord)
                    .Where(r => r.Status == "Available")
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy danh sách phòng available");
                return new List<Room>();
            }
        }

        public async Task<Room?> GetRoomByIdAsync(int id)
        {
            try
            {
                return await _context.Rooms
                    .Include(r => r.RoomImages)
                    .Include(r => r.Landlord)
                    .FirstOrDefaultAsync(r => r.RoomID == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi lấy phòng ID {id}");
                return null;
            }
        }

        public async Task<List<Room>> SearchRoomsAsync(string keyword, string district, decimal? maxPrice)
        {
            try
            {
                var query = _context.Rooms
                    .Include(r => r.RoomImages)
                    .Include(r => r.Landlord)
                    .Where(r => r.Status == "Available")
                    .AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    query = query.Where(r => r.Title.Contains(keyword)
                                          || (r.Description != null && r.Description.Contains(keyword))
                                          || r.Address.Contains(keyword));
                }

                if (!string.IsNullOrEmpty(district))
                {
                    query = query.Where(r => r.DistrictName != null && r.DistrictName.Contains(district));
                }

                if (maxPrice.HasValue)
                {
                    query = query.Where(r => r.BasePrice <= maxPrice.Value);
                }

                return await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tìm kiếm phòng");
                return new List<Room>();
            }
        }

        public async Task<List<string>> GetAllDistrictsAsync()
        {
            try
            {
                var districts = await _context.Rooms
                    .Where(r => r.Status == "Available" && !string.IsNullOrEmpty(r.DistrictName))
                    .Select(r => r.DistrictName!)
                    .Distinct()
                    .OrderBy(d => d)
                    .ToListAsync();

                return districts;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy danh sách quận");
                return new List<string>();
            }
        }

        public async Task<List<Room>> GetAllRoomsAsync()
        {
            try
            {
                return await _context.Rooms
                    .Include(r => r.RoomImages)
                    .Include(r => r.Landlord)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi GetAllRoomsAsync");
                return new List<Room>();
            }
        }

        public async Task<int> GetRoomCountAsync(bool availableOnly = false)
        {
            try
            {
                if (availableOnly)
                {
                    return await _context.Rooms.CountAsync(r => r.Status == "Available");
                }
                return await _context.Rooms.CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi GetRoomCountAsync");
                return 0;
            }
        }
    }
}