using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace QLPhongTro.Filters
{
    public class ApiExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            // Chỉ xử lý nếu request là API (bắt đầu bằng /api/)
            if (context.HttpContext.Request.Path.StartsWithSegments("/api"))
            {
                var error = new
                {
                    Success = false,
                    Message = context.Exception.Message,
                    Type = context.Exception.GetType().Name
                };

                context.Result = new ObjectResult(error) { StatusCode = 500 };
                context.ExceptionHandled = true;
            }
        }
    }
}   