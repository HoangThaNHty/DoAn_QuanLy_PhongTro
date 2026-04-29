using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    public class RoomImage
    {
        [Key]
        public int ImageID { get; set; }
        public string ImageUrl { get; set; }
        public int RoomID { get; set; }

        [ForeignKey(nameof(RoomID))]
        public Room Room { get; set; }

        public bool IsThumbnail { get; set; } = false;
    }
}
