using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    public class PaymentTransaction
    {
        [Key]
        public int TransactionID { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderId { get; set; }

        [StringLength(20)]
        public string PaymentMethod { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public string? TransactionData { get; set; }

        public string? BankCode { get; set; }

        public string? CardType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? PaymentDate { get; set; }

        public string? IPAddress { get; set; }

        public string? UserID { get; set; }

        public string? Description { get; set; }

        // Navigation property
        [ForeignKey("UserID")]
        public virtual ApplicationUser? User { get; set; }
    }
}