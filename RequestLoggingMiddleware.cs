using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Generate a short 8-character correlation ID
        string correlationId = Guid.NewGuid().ToString("N")[..8];

        // 2. CRUCIAL: Set the header BEFORE await next(context) so it isn't locked out later
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        // 3. Start the performance stopwatch
        var stopwatch = Stopwatch.StartNew();

        // 4. Log on entry (Phase 1)
        _logger.LogInformation("➡️ Inbound: {Method} {Path} | ID: {CorrelationId}", 
            context.Request.Method, context.Request.Path, correlationId);

        // 5. Pass control downstream
        await _next(context);

        // 6. Stop stopwatch after returning from downstream processing
        stopwatch.Stop();

        // 7. Log on exit (Phase 2)
        _logger.LogInformation("⬅️ Outbound: {Status} | Time: {Elapsed}ms | ID: {CorrelationId}", 
            context.Response.StatusCode, stopwatch.ElapsedMilliseconds, correlationId);
    }
}
