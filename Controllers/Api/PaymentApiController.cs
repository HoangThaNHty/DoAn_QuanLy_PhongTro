using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLPhongTro.Models.ViewModels;
using QLPhongTro.Services.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace QLPhongTro.Controllers.Api
{
    [Route("api/payment")]
    [ApiController]
    [Authorize]
    public class PaymentApiController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentApiController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Vui lòng đăng nhập lại." });
            }

            var result = await _paymentService.ProcessPaymentAsync(request.InvoiceId, userId);

            if (result)
            {
                return Ok(new { message = "Thanh toán thành công!" });
            }
            else
            {
                return BadRequest(new { message = "Thanh toán thất bại hoặc hóa đơn đã trả." });
            }
        }
    }
}