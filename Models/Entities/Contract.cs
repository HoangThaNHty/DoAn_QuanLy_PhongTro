using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    [Table("Contracts")]
    public class Contract
    {
        [Key]
        public int ContractID { get; set; }
        public int RoomID { get; set; }
        public int TenantID { get; set; } // Người thuê (User)
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyPrice { get; set; }
        public string Status { get; set; } = "Active";

        [ForeignKey("RoomID")] public Room Room { get; set; }
        [ForeignKey("TenantID")] public User Tenant { get; set; }
    }
}