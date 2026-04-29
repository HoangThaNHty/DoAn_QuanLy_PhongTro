using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    [Table("Reviews")]
    public class Review
    {
        [Key]
        public int ReviewID { get; set; }
        public int RoomID { get; set; }
        public int UserID { get; set; }
        public int Rating { get; set; } // 1-5 sao
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("UserID")] public User User { get; set; }
    }
}