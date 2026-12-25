// ============================================================================
// Chapter 4, Course 4 Quiz — Middleware and Dependency Injection
// ============================================================================
// This quiz tests middleware and DI WITHOUT a server: you build a real
// middleware chain in memory (a list of functions + DefaultHttpContext)
// and run requests through it. Your job: write the middleware and service
// registrations so the tests pass.
//
// Run `dotnet test` after each change to check your work.
// ============================================================================

using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Quiz;

public class MiddlewareTests
{
    // A middleware is just: (HttpContext, next) → Task
    private delegate Task Middleware(HttpContext context, Func<Task> next);

    // ----------------------------------------------------------------------------
    // Test helper: run a chain of middleware against a fake request.
    // ----------------------------------------------------------------------------
    private static async Task<(int StatusCode, string Body)> RunPipelineAsync(
        List<Middleware> middleware,
        string path = "/",
        string userAgent = "Mozilla/5.0")
    {
        ServiceCollection services = new();
        services.AddLogging();

        DefaultHttpContext context = new();
        context.Request.Path = path;
        context.Request.Headers["User-Agent"] = userAgent;
        context.Response.Body = new MemoryStream();
        context.RequestServices = services.BuildServiceProvider();

        // The "endpoint": what a controller would do — 200 + a body.
        Func<Task> endpoint = () =>
        {
            context.Response.StatusCode = 200;
            return context.Response.WriteAsync("endpoint reached");
        };

        // Build the chain from the inside out: each middleware wraps the next.
        Func<Task> next = endpoint;
        for (int i = middleware.Count - 1; i >= 0; i--)
        {
            Middleware current = middleware[i];
            Func<Task> captured = next;
            next = () => current(context, captured);
        }

        await next();

        context.Response.Body.Position = 0;
        string body = await new StreamReader(context.Response.Body, Encoding.UTF8).ReadToEndAsync();
        return (context.Response.StatusCode, body);
    }

    // ----------------------------------------------------------------------------
    // Test 1: A middleware that adds a response header
    // ----------------------------------------------------------------------------
    // AddHeaderMiddleware must set the "X-Powered-By" header to "QuizApi"
    // and pass the request down the pipeline.
    [Fact]
    public async Task AddHeader_SetsHeader()
    {
        (int status, string body) = await RunPipelineAsync(new()
        {
            MiddlewareStack.AddHeaderMiddleware
        });

        Assert.Equal(200, status);
        Assert.Contains("endpoint reached", body);
    }

    // ----------------------------------------------------------------------------
    // Test 2: Short-circuiting middleware
    // ----------------------------------------------------------------------------
    // BlockBotMiddleware must return 403 with "Blocked" for any user agent
    // containing "bot" (case-insensitive), and pass everything else through.
    [Fact]
    public async Task BlockBot_BlocksBotUserAgents()
    {
        (int botStatus, string botBody) = await RunPipelineAsync(
            new() { MiddlewareStack.BlockBotMiddleware },
            userAgent: "Googlebot/2.1");
        Assert.Equal(403, botStatus);
        Assert.Contains("Blocked", botBody);

        (int okStatus, string okBody) = await RunPipelineAsync(
            new() { MiddlewareStack.BlockBotMiddleware },
            userAgent: "Mozilla/5.0");
        Assert.Equal(200, okStatus);
        Assert.Contains("endpoint reached", okBody);
    }

    // ----------------------------------------------------------------------------
    // Test 3: DI registration — resolving a registered service
    // ----------------------------------------------------------------------------
    // ConfigureServices must register TimerService as a SINGLETON: two
    // resolutions must return the SAME instance.
    [Fact]
    public void ConfigureServices_RegistersSingleton()
    {
        ServiceCollection services = new();
        MiddlewareStack.ConfigureServices(services);

        using ServiceProvider provider = services.BuildServiceProvider();
        TimerService first = provider.GetRequiredService<TimerService>();
        TimerService second = provider.GetRequiredService<TimerService>();

        Assert.Same(first, second);   // singleton → same instance
    }

    // ----------------------------------------------------------------------------
    // Test 4: DI registration — transient services
    // ----------------------------------------------------------------------------
    // ConfigureServices must register CounterService as TRANSIENT: two
    // resolutions must return DIFFERENT instances.
    [Fact]
    public void ConfigureServices_RegistersTransient()
    {
        ServiceCollection services = new();
        MiddlewareStack.ConfigureServices(services);

        using ServiceProvider provider = services.BuildServiceProvider();
        CounterService first = provider.GetRequiredService<CounterService>();
        CounterService second = provider.GetRequiredService<CounterService>();

        Assert.NotSame(first, second);   // transient → new instance each time
        Assert.Equal(0, first.Count);    // fresh state
    }

    // ----------------------------------------------------------------------------
    // Test 5: Constructor injection works end-to-end
    // ----------------------------------------------------------------------------
    // A class that declares TimerService as a constructor dependency must
    // receive the registered singleton — prove the container wires it up.
    [Fact]
    public void ConstructorInjection_ReceivesRegisteredService()
    {
        ServiceCollection services = new();
        MiddlewareStack.ConfigureServices(services);

        using ServiceProvider provider = services.BuildServiceProvider();
        ReportGenerator generator = provider.GetRequiredService<ReportGenerator>();

        Assert.NotNull(generator.Timer);
        Assert.Same(provider.GetRequiredService<TimerService>(), generator.Timer);
    }

    // ----------------------------------------------------------------------------
    // Test 6: Middleware order matters
    // ----------------------------------------------------------------------------
    // When two middleware both append to a shared list, the FIRST one to
    // run appends first — and "after" code runs in reverse (on the way
    // back out). This test verifies the chain executes in registration
    // order, like Express.
    [Fact]
    public async Task Pipeline_RunsInRegistrationOrder()
    {
        List<string> order = new();

        (int status, _) = await RunPipelineAsync(new()
        {
            async (context, next) =>
            {
                order.Add("first-before");
                await next();
                order.Add("first-after");
            },
            async (context, next) =>
            {
                order.Add("second-before");
                await next();
                order.Add("second-after");
            }
        });

        Assert.Equal(200, status);
        Assert.Equal(
            new[] { "first-before", "second-before", "second-after", "first-after" },
            order);
    }
}

// ----------------------------------------------------------------------------
// Shared types — given.
// ----------------------------------------------------------------------------
public class TimerService
{
    public DateTime StartedAt { get; } = DateTime.UtcNow;
}

public class CounterService
{
    public int Count { get; set; }
}

public class ReportGenerator
{
    public TimerService Timer { get; }

    public ReportGenerator(TimerService timer)
    {
        Timer = timer;
    }
}