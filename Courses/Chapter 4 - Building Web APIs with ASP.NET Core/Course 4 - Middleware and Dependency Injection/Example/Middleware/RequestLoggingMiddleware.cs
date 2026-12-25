// ============================================================================
// Chapter 4, Course 4 — Middleware/RequestLoggingMiddleware.cs
// ============================================================================
// A custom middleware that logs every request and how long it took.
//
// Express equivalent:
//   app.use((req, res, next) => {
//     const start = Date.now();
//     res.on('finish', () => console.log(`${req.method} ${req.path} ${Date.now() - start}ms`));
//     next();
//   });
//
// The difference: in Express you juggle callbacks/events; in ASP.NET Core
// you simply `await next()` and continue after it — async/await makes the
// pipeline read top-to-bottom.
// ============================================================================

namespace Example.Middleware;

// ----------------------------------------------------------------------------
// Concept: The middleware shape
// ----------------------------------------------------------------------------
// Every middleware is a method taking (HttpContext, Func<Task>) and
// returning Task. `next` is the rest of the pipeline — await it to
// continue, or skip it to short-circuit.
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<RequestLoggingMiddleware> logger;

    // ----------------------------------------------------------------------------
    // Concept: Injecting dependencies INTO middleware
    // ----------------------------------------------------------------------------
    // Middleware constructors receive IServiceProvider-resolved services —
    // here, ILogger (from AddLogging, which AddControllers pulls in).
    // This is DI inside the pipeline itself.
    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    // ----------------------------------------------------------------------------
    // The Invoke method — what actually runs per request
    // ----------------------------------------------------------------------------
    public async Task InvokeAsync(HttpContext context)
    {
        // Before: note the start time and log the incoming request.
        DateTime start = DateTime.UtcNow;
        logger.LogInformation("→ {Method} {Path}", context.Request.Method, context.Request.Path);

        // During: run the rest of the pipeline (and everything after it).
        await next(context);

        // After: log the outcome and duration. Note we're back in the SAME
        // middleware after next() completes — like a try/finally around
        // the downstream pipeline.
        long elapsedMs = (long)(DateTime.UtcNow - start).TotalMilliseconds;
        logger.LogInformation("← {Method} {Path} → {Status} in {Elapsed}ms",
            context.Request.Method, context.Request.Path, context.Response.StatusCode, elapsedMs);
    }
}

// ----------------------------------------------------------------------------
// Concept: The extension-method pattern
// ----------------------------------------------------------------------------
// `app.UseRequestLogging()` reads nicely because of this extension method —
// the standard ASP.NET Core idiom for adding middleware. It builds the
// middleware and inserts it into the pipeline.
public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestLoggingMiddleware>();
    }
}