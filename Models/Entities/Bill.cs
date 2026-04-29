using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    public class Bill
    {
        [Key]
        public int BillID { get; set; }

        public int ContractID { get; set; }
        [ForeignKey("ContractID")]
        public virtual RentalContract Contract { get; set; }

        public string Title { get; set; } // VD: Tiền phòng tháng 12
        public decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsPaid { get; set; } = false;
        public DateTime? PaymentDate { get; set; }
    }
}
