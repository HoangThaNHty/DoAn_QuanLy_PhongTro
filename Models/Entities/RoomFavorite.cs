using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    [Table("RoomFavorites")]
    public class RoomFavorite
    {
        [Key]
        public int FavoriteID { get; set; }
        public int UserID { get; set; }
        public int RoomID { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}