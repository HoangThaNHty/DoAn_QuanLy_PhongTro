using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    public class RentalContract
    {
        [Key]
        public int ContractID { get; set; }

        public int RoomID { get; set; }
        [ForeignKey(nameof(RoomID))]
        public Room Room { get; set; }

        public string TenantGuid { get; set; }
        [ForeignKey(nameof(TenantGuid))]
        public ApplicationUser Tenant { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? EndDate { get; set; }
        public decimal AgreedPrice { get; set; }

        public int Status { get; set; } = 0; // 0: Chờ duyệt



    }
}
