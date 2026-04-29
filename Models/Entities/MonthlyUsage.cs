using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    [Table("MonthlyUsage")]
    public class MonthlyUsage
    {
        [Key]
        public int UsageID { get; set; }
        public int RoomID { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int ServiceConfigID { get; set; }
        public double OldIndex { get; set; }
        public double NewIndex { get; set; }

        [ForeignKey("ServiceConfigID")]
        public ServiceConfig? ServiceConfig { get; set; }
    }
}