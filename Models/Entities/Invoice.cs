using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    public class Invoice
    {
        [Key]
        public int InvoiceID { get; set; }

        // FK đến Room
        public int RoomID { get; set; }
        public Room Room { get; set; }

        // FK đến User (người thuê)
        public string TenantGuid { get; set; }   // khóa ngoại

        [ForeignKey(nameof(TenantGuid))]
        public ApplicationUser Tenant { get; set; }


        // Tháng - Năm
        public int Month { get; set; }
        public int Year { get; set; }

        // Tiền phòng
        public decimal RoomCharge { get; set; }

        // Tiền dịch vụ
        public decimal ServiceCharge { get; set; }

        // Tổng tiền = RoomCharge + ServiceCharge
        public decimal TotalAmount { get; set; }

        public decimal Amount { get; set; }

        // Trạng thái thanh toán
        public string PaymentStatus { get; set; } = "Unpaid";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? Note { get; set; }

    }
}
