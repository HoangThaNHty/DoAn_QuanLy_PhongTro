using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    public class Room
    {
        [Key]
        public int RoomID { get; set; }

        // Chủ phòng
        [Required]
        public string OwnerId { get; set; } = null!;

        [ForeignKey(nameof(OwnerId))]
        public ApplicationUser Owner { get; set; } = null!;

        // Chủ nhà (OPTIONAL)
        public string? LandlordId { get; set; }

        [ForeignKey(nameof(LandlordId))]
        public ApplicationUser? Landlord { get; set; }

        public string Title { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? DistrictName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public decimal? Area { get; set; }
        public decimal BasePrice { get; set; }
        public string? Description { get; set; }

        public string Status { get; set; } = "Available";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<RoomImage> RoomImages { get; set; } = new List<RoomImage>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public ICollection<RentalContract> RentalContracts { get; set; } = new List<RentalContract>();
    }
}