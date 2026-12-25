// ============================================================================
// YOUR TASK: implement the middleware and DI registration below.
// ============================================================================
// Read `MiddlewareTests.cs` for the exact expected behavior. You need to:
//   1. Write AddHeaderMiddleware — sets a response header, then continues
//   2. Write BlockBotMiddleware — 403 for bot user agents, pass others
//   3. Write ConfigureServices — register TimerService (singleton),
//      CounterService (transient), and ReportGenerator (transient)
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Quiz;

public static class MiddlewareStack
{
    // ----------------------------------------------------------------------------
    // TODO #1: Implement AddHeaderMiddleware:
    //   set the response header "X-Powered-By" to "QuizApi", then call
    //   `await next()` to continue the pipeline.
    // ----------------------------------------------------------------------------
    public static async Task AddHeaderMiddleware(HttpContext context, Func<Task> next)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #2: Implement BlockBotMiddleware:
    //   if the User-Agent header contains "bot" (case-insensitive), set
    //   the status code to 403 (StatusCodes.Status403Forbidden), write
    //   "Blocked" to the response body, and RETURN WITHOUT calling next
    //   (short-circuit). Otherwise call `await next()`.
    // ----------------------------------------------------------------------------
    public static async Task BlockBotMiddleware(HttpContext context, Func<Task> next)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #3: Implement ConfigureServices:
    //   register TimerService as a SINGLETON (AddSingleton),
    //   CounterService as TRANSIENT (AddTransient), and
    //   ReportGenerator as TRANSIENT (the container injects its
    //   TimerService constructor dependency automatically).
    // ----------------------------------------------------------------------------
    public static void ConfigureServices(IServiceCollection services)
    {
        throw new NotImplementedException();
    }
}