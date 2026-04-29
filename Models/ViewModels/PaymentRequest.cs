namespace QLPhongTro.Models.ViewModels
{
    public class PaymentRequest
    {
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "Momo";
    }
}