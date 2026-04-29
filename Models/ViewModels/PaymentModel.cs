namespace QLPhongTro.Models.ViewModels
{
    // Class kết quả trả về
    public class PaymentResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Url { get; set; } // Link thanh toán
        public string PaymentUrl { get; set; } // Dự phòng nếu code dùng tên này
    }

    // Class nhận dữ liệu callback (Momo/VnPay gọi về)
    public class PaymentCallbackRequest
    {
        public string OrderId { get; set; }
        public string TransactionId { get; set; }
        public string ErrorCode { get; set; }
        public string LocalMessage { get; set; }
        public decimal Amount { get; set; }
    }

    // Enum trạng thái
    public enum PaymentStatus
    {
        Pending,
        Paid,
        Failed,
        Cancelled
    }
}