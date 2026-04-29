using System.Threading.Tasks;

namespace QLPhongTro.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<bool> ProcessPaymentAsync(int invoiceId, string userId);

        Task<bool> UpdateInvoicePaymentAsync(int invoiceId, string status, string transactionId);
    }
}