namespace QLPhongTro.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Lỗi hệ thống: {ex}");
                // Chuyển hướng về trang lỗi mặc định
                if (!httpContext.Response.HasStarted)
                {
                    httpContext.Response.Redirect("/Home/Error");
                }
            }
        }
    }
}