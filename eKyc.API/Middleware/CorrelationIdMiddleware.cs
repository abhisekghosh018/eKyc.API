using Serilog;
using Serilog.Context;

namespace eKyc.API.Middleware;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task Invoke(HttpContext context)
    {
        var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault() ?? Guid.NewGuid().ToString();
        context.Items["CorrelationId"] = correlationId;
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            Log.Information("Correlation middleware executed with {CorrelationId}", correlationId);
            await _next(context);
        }
    }
}