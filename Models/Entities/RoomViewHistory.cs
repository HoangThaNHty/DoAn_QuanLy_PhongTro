using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    [Table("RoomViewHistory")]
    public class RoomViewHistory
    {
        [Key]
        public int HistoryID { get; set; }

        public int UserID { get; set; }
        public int RoomID { get; set; }

        public DateTime ViewedAt { get; set; } = DateTime.Now;
    }
}
