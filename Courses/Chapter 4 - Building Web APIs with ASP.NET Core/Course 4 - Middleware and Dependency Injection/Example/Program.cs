// ============================================================================
// Chapter 4, Course 4 — Middleware and Dependency Injection
// ============================================================================
// Two superpowers of ASP.NET Core:
//
// 1. MIDDLEWARE — a pipeline of functions that process every request.
//    If you've used Express, this is app.use(): each middleware either
//    handles the request or passes it to the next one.
//
// 2. DEPENDENCY INJECTION (DI) — you declare what a class NEEDS
//    (constructor parameters), and the framework builds and hands them
//    over. No manual `new`, no global service locators. Express has no
//    built-in equivalent; NestJS and Fastify plugins come closest.
//
// This app: a custom logging middleware + a GreetingService injected into
// a controller. Run with `dotnet run` and watch the console.
// ============================================================================

using Example.Middleware;
using Example.Services;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------------------------
// Concept #1: Registering services (the DI container)
// ----------------------------------------------------------------------------
// `builder.Services` is an IServiceCollection — a list of "what to build
// and how". Three lifetimes matter:
//
//   AddSingleton<T>  — one instance for the whole app lifetime
//   AddScoped<T>     — one instance per REQUEST (the common default;
//                      EF Core DbContexts are scoped)
//   AddTransient<T>  — a new instance every time it's requested
//
// Like registering providers in NestJS, or decorating modules in Angular.
builder.Services.AddSingleton<GreetingService>();   // stateless → singleton
builder.Services.AddScoped<RequestCounter>();        // per-request state → scoped
builder.Services.AddControllers();

var app = builder.Build();

// ----------------------------------------------------------------------------
// Concept #2: Custom middleware
// ----------------------------------------------------------------------------
// `app.UseSomething()` adds a stage to the pipeline. Order matters —
// middleware runs in the order it was added (like Express).
//
// This one logs every request and its duration:
app.UseRequestLogging();

// ----------------------------------------------------------------------------
// Concept #3: Short-circuiting middleware
// ----------------------------------------------------------------------------
// Middleware can END the pipeline early (like Express res.send() without
// next()). This one blocks any path starting with /admin:
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/admin"))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        await context.Response.WriteAsync("Access denied by middleware.");
        return;   // never call next → controller never runs
    }

    await next();   // pass the request down the pipeline
});

// ----------------------------------------------------------------------------
// Concept #4: The rest of the pipeline
// ----------------------------------------------------------------------------
app.MapControllers();

app.Run();