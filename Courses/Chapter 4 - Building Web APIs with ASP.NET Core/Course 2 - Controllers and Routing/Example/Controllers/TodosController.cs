// ============================================================================
// Chapter 4, Course 2 — Controllers/TodosController.cs
// ============================================================================
// A controller-based API for todo items, with every concept from the
// course annotated inline.
//
// Express comparison for the whole file:
//   const router = express.Router();
//   router.get('/', ...)        →  [HttpGet]
//   router.get('/:id', ...)     →  [HttpGet("{id}")]
//   router.post('/', ...)       →  [HttpPost]
//   app.use('/api/todos', router)  →  [Route("api/[controller]")]
// ============================================================================

using Microsoft.AspNetCore.Mvc;

namespace Example.Controllers;

// ----------------------------------------------------------------------------
// Concept #3: [ApiController]
// ----------------------------------------------------------------------------
// Marks the class as an API controller. Effects:
//   - Automatic model validation (invalid bodies → 400, no manual checks)
//   - Attribute routing required (no conventional "controller/action" URLs)
//   - Problem details for error responses
// Like decorating a class with @Controller in NestJS, or marking a module
// as an API in Fastify.
[ApiController]

// ----------------------------------------------------------------------------
// Concept #4: [Route] — the route prefix
// ----------------------------------------------------------------------------
// "[controller]" is a TOKEN replaced by the controller name minus "Controller"
// → "Todos". So all actions live under /api/todos.
// Compare: app.use('/api/todos', router) in Express.
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    // The in-memory "database" — in a real app this comes from a database
    // via dependency injection (Course 4) or EF Core (Course 3).
    private static readonly List<TodoItem> Todos = new()
    {
        new TodoItem { Id = 1, Title = "Learn controllers", Done = true },
        new TodoItem { Id = 2, Title = "Build an API", Done = false }
    };

    private static int nextId = 3;

    // ----------------------------------------------------------------------------
    // Concept #5: [HttpGet] — GET api/todos
    // ----------------------------------------------------------------------------
    // Returns the whole list. Returning the list directly serializes it to
    // JSON with a 200 — like res.json(todos).
    //
    // Optional query parameter: [FromQuery] binds ?done=true from the query
    // string (like req.query.done).
    [HttpGet]
    public ActionResult<IEnumerable<TodoItem>> Get([FromQuery] bool? done = null)
    {
        IEnumerable<TodoItem> result = done.HasValue
            ? Todos.Where(t => t.Done == done.Value)
            : Todos;

        return Ok(result);   // Ok(...) ≈ res.json(...) with 200
    }

    // ----------------------------------------------------------------------------
    // Concept #6: Route parameters — GET api/todos/{id}
    // ----------------------------------------------------------------------------
    // {id} in the route template binds to the `id` parameter automatically
    // (like req.params.id, but typed and converted).
    //
    // ActionResult<T> means "either a T with 200, or an IActionResult error" —
    // it lets you return NotFound() without fighting the type system.
    [HttpGet("{id:int}")]
    public ActionResult<TodoItem> GetById(int id)
    {
        TodoItem? todo = Todos.FirstOrDefault(t => t.Id == id);

        // NotFound() ≈ res.status(404).json({ error: ... })
        return todo is not null ? Ok(todo) : NotFound(new { error = $"Todo {id} not found" });
    }

    // ----------------------------------------------------------------------------
    // Concept #7: [HttpPost] with a body — POST api/todos
    // ----------------------------------------------------------------------------
    // A complex-type parameter ([FromBody] is implied for [ApiController])
    // binds from the JSON request body — like req.body, but validated.
    //
    // CreatedAtAction returns 201 + a Location header pointing at the new
    // resource — like res.status(201).location(...).json(...).
    [HttpPost]
    public ActionResult<TodoItem> Create(NewTodo request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            // BadRequest() ≈ res.status(400).json({ error: ... })
            return BadRequest(new { error = "Title is required" });
        }

        TodoItem todo = new()
        {
            Id = nextId++,
            Title = request.Title.Trim(),
            Done = false
        };
        Todos.Add(todo);

        // The first argument is the action NAME, second the route values:
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    // ----------------------------------------------------------------------------
    // Concept #8: [HttpPut] — PUT api/todos/{id}
    // ----------------------------------------------------------------------------
    [HttpPut("{id:int}")]
    public ActionResult<TodoItem> Update(int id, TodoItem update)
    {
        TodoItem? todo = Todos.FirstOrDefault(t => t.Id == id);
        if (todo is null)
        {
            return NotFound(new { error = $"Todo {id} not found" });
        }

        todo.Title = update.Title;
        todo.Done = update.Done;
        return Ok(todo);
    }

    // ----------------------------------------------------------------------------
    // Concept #9: [HttpDelete] — DELETE api/todos/{id}
    // ----------------------------------------------------------------------------
    // NoContent() → 204 with no body — like res.status(204).send().
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        TodoItem? todo = Todos.FirstOrDefault(t => t.Id == id);
        if (todo is null)
        {
            return NotFound(new { error = $"Todo {id} not found" });
        }

        Todos.Remove(todo);
        return NoContent();
    }
}

// ----------------------------------------------------------------------------
// The resource model. Separating "what clients send" (NewTodo/TodoUpdate)
// from "what we store" (TodoItem) prevents mass-assignment bugs.
// ----------------------------------------------------------------------------
public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool Done { get; set; }
}

// What clients POST — no Id (the server assigns it).
public record NewTodo(string Title);