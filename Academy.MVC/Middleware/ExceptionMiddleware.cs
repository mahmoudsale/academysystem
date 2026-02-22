using Serilog.Context;

namespace Academy.MVC.Middleware
{
    //public class ExceptionMiddleware
    //{
    //    private readonly RequestDelegate _next;
    //    private readonly ILogger<ExceptionMiddleware> _logger;

    //    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    //    {
    //        _next = next;
    //        _logger = logger;
    //    }

    //    public async Task InvokeAsync(HttpContext context)
    //    {
    //        try
    //        {
    //            await _next(context);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "An unhandled exception occurred");
    //            //await HandleExceptionAsync(context, ex);
    //        }
    //    }

    //}


    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHttpContextAccessor _http;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHttpContextAccessor http)
        {
            _next = next;
            _logger = logger;
            _http = http;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var userId = context.User?.Identity?.IsAuthenticated == true
                    ? context.User.FindFirst("UserId")?.Value
                    : null;

                var userName = context.User?.Identity?.IsAuthenticated == true
                    ? context.User.Identity.Name
                    : "Anonymous";

                var ip = context.Connection.RemoteIpAddress?.ToString();
                var correlationId = Guid.NewGuid();

                LogContext.PushProperty("UserId", userId);
                LogContext.PushProperty("UserName", userName);
                LogContext.PushProperty("Path", context.Request.Path);
                LogContext.PushProperty("QueryString", context.Request.QueryString.ToString());
                LogContext.PushProperty("IpAddress", ip);
                LogContext.PushProperty("CorrelationId", correlationId);

                _logger.LogError(ex, "Unhandled exception occurred");

                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("An error occurred while processing your request.");
            }
        }
    }

}
