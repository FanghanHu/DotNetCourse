// ============================================================================
// Chapter 4 Final Project — Middleware/RequestLoggingMiddleware.cs
// ============================================================================
// Custom middleware logging every request and its duration — the same
// pattern as Course 4's example, reused here in a production-shaped app.
// ============================================================================

namespace LibraryApi.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<RequestLoggingMiddleware> logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        DateTime start = DateTime.UtcNow;

        logger.LogInformation("→ {Method} {Path}", context.Request.Method, context.Request.Path);

        await next(context);

        long elapsedMs = (long)(DateTime.UtcNow - start).TotalMilliseconds;
        logger.LogInformation("← {Method} {Path} → {Status} in {Elapsed}ms",
            context.Request.Method, context.Request.Path, context.Response.StatusCode, elapsedMs);
    }
}

public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestLoggingMiddleware>();
    }
}