using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    [Table("ServiceConfig")]
    public class ServiceConfig
    {
        [Key]
        public int ConfigID { get; set; }
        public int RoomID { get; set; }
        public string? ServiceName { get; set; }
        public decimal? UnitPrice { get; set; }
        public string? UnitType { get; set; }

        [ForeignKey("RoomID")]
        public Room? Room { get; set; }
    }
}