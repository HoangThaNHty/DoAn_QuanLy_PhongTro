using Microsoft.AspNetCore.Identity;

namespace QLPhongTro.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? AvatarUrl { get; set; } = "/images/avatars/default.png";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Quan hệ 1 User -> nhiều phòng
        public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
