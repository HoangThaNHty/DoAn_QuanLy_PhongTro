using QLPhongTro.Data;
using QLPhongTro.Models.Entities;
using QLPhongTro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace QLPhongTro.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;

        public PaymentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ProcessPaymentAsync(int invoiceId, string userId)
        {
            try
            {
                var invoice = await _context.Invoices.FindAsync(invoiceId);

                // Nếu hóa đơn không tồn tại hoặc đã thanh toán
                if (invoice == null || invoice.PaymentStatus == "Paid") return false;

                //  Cập nhật trạng thái hóa đơn
                invoice.PaymentStatus = "Paid";

                //  Tạo lịch sử giao dịch
                var transaction = new PaymentTransaction
                {
                    OrderId = Guid.NewGuid().ToString(),
                    Amount = invoice.TotalAmount,
                    PaymentMethod = "System_Mock",
                    CreatedAt = DateTime.Now,
                    PaymentDate = DateTime.Now,
                    Status = "Success",
                    UserID = userId, // Lưu ID người thanh toán
                    Description = $"Thanh toán hóa đơn #{invoiceId}"
                };

                _context.PaymentTransactions.Add(transaction);

                // Lưu tất cả vào Database
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Payment Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateInvoicePaymentAsync(int invoiceId, string status, string transactionId)
        {
            var invoice = await _context.Invoices.FindAsync(invoiceId);
            if (invoice != null)
            {
                invoice.PaymentStatus = status;
                if (!string.IsNullOrEmpty(transactionId))
                {
                    invoice.Note += $" | TransID: {transactionId}";
                }
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}