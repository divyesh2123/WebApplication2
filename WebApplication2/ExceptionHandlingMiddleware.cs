using System.Diagnostics;

namespace WebApplication2
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // 🔥 Log error (structured)
            _logger.LogError(ex,
                "Unhandled Exception | Path: {Path} | TraceId: {TraceId}",
                context.Request.Path,
                context.TraceIdentifier);

            // ⚠️ Clear response
            context.Response.Clear();


            // ✅ Store traceId (optional via query)
            var traceId = context.TraceIdentifier;

            // ✅ Set proper status code


            context.Response.Redirect($"/Home/Error?traceId={traceId}");

            await Task.CompletedTask;
        }
    }
}
