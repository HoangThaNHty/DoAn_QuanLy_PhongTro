using System.ComponentModel.DataAnnotations;

namespace QLPhongTro.Models.ViewModels.Rooms
{
    public class EditRoomViewModel
    {
        [Required]
        public int RoomID { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public string Address { get; set; } = null!;

        public string District { get; set; } = string.Empty;
        public double Area { get; set; }
        public decimal BasePrice { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; } = "Available";

        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}