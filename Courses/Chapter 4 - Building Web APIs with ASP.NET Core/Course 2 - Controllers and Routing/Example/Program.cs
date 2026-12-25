// ============================================================================
// Chapter 4, Course 2 — Controllers and Routing
// ============================================================================
// Minimal APIs (Course 1) are great for small surfaces. For bigger apps,
// ASP.NET Core encourages CONTROLLERS: classes grouped by resource, with
// attribute-based routing — think of Express routers, but declared with
// attributes instead of middleware chains.
//
//   Express.js                          ASP.NET Core Controllers
//   -----------                         --------------------
//   const router = express.Router();    [ApiController]
//   router.get('/todos', handler)       [HttpGet] public IActionResult Get()
//   router.post('/todos', handler)      [HttpPost] public IActionResult Create(...)
//   app.use('/api/todos', router)       [Route("api/[controller]")]
//
// Run with `dotnet run`. The controller lives in Controllers/TodosController.cs.
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------------------------
// Concept #1: Registering controllers
// ----------------------------------------------------------------------------
// `AddControllers()` tells the DI container and routing system to scan
// the assembly for [ApiController] classes and wire up their routes.
// Without this line, your controllers would be ignored — the app would
// start but every request would 404.
builder.Services.AddControllers();

var app = builder.Build();

// ----------------------------------------------------------------------------
// Concept #2: Mapping the controller routes
// ----------------------------------------------------------------------------
// `MapControllers()` adds the endpoint-routing middleware that dispatches
// incoming requests to your controller actions. (Compare: app.use(router).)
app.MapControllers();

app.Run();