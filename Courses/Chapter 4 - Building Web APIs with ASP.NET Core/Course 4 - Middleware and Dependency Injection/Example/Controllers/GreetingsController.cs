// ============================================================================
// Chapter 4, Course 4 — Controllers/GreetingsController.cs
// ============================================================================
// A controller that receives its dependencies through the constructor —
// the framework builds them from the DI container automatically.
//
// Express/NestJS comparison:
//   - Express: you'd require/import services manually or hang them off req
//   - NestJS: @Injectable() + constructor params — nearly identical to this
// ============================================================================

using Example.Services;
using Microsoft.AspNetCore.Mvc;

namespace Example.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GreetingsController : ControllerBase
{
    // ----------------------------------------------------------------------------
    // Concept: Constructor injection
    // ----------------------------------------------------------------------------
    // The controller declares what it needs; the DI container resolves the
    // graph and calls this constructor for you. No `new GreetingService()`
    // anywhere — that's the whole point of DI: you depend on ABSTRACTIONS,
    // the container provides implementations.
    private readonly GreetingService greeting;
    private readonly RequestCounter counter;
    private readonly ILogger<GreetingsController> logger;

    public GreetingsController(GreetingService greeting, RequestCounter counter, ILogger<GreetingsController> logger)
    {
        this.greeting = greeting;
        this.counter = counter;
        this.logger = logger;
    }

    // ----------------------------------------------------------------------------
    // Using injected services
    // ----------------------------------------------------------------------------
    [HttpGet("{name}")]
    public ActionResult<string> Get(string name)
    {
        // The counter is SCOPED: this request gets its own instance, so
        // Current is always 1 here — each request starts fresh.
        counter.Increment();

        logger.LogInformation("Greeting requested for {Name}", name);

        return Ok(greeting.Greet(name));
    }

    // ----------------------------------------------------------------------------
    // Demonstrating the scoped lifetime: two requests, two counters
    // ----------------------------------------------------------------------------
    [HttpGet("count/{name}")]
    public ActionResult<object> Count(string name)
    {
        counter.Increment();
        counter.Increment();

        // Scoped service → Current reflects only THIS request's calls:
        return Ok(new { name, thisRequestCount = counter.Current });
    }
}