// ============================================================================
// Chapter 3, Course 2 — LINQ (Language Integrated Query)
// ============================================================================
// If you've used JavaScript array methods — `filter`, `map`, `sort`,
// `find`, `reduce` — you already know the IDEA of LINQ. The syntax is
// slightly different (PascalCase methods, lambda expressions with `=>`),
// but the mental model is the same: describe WHAT you want, not HOW to
// loop over it.
//
// One big C# difference: LINQ is LAZY. `.Where(...)` doesn't run until you
// actually enumerate the results (foreach, ToList, Count...). Chains of
// operations compose into a single pass — efficient, but it means nothing
// happens "until you ask".
//
// Run with `dotnet run`.
// ============================================================================

// ----------------------------------------------------------------------------
// Setup: a small dataset to query
// ----------------------------------------------------------------------------
// (The Book record is defined at the BOTTOM of this file — top-level
// statements must come before type declarations. See Chapter 2, Course 1.)
List<Book> library = new()
{
    new Book("The Hobbit", "Fantasy", 310, 4.8),
    new Book("Neuromancer", "Sci-Fi", 271, 4.1),
    new Book("Pride and Prejudice", "Romance", 432, 4.5),
    new Book("Snow Crash", "Sci-Fi", 440, 4.0),
    new Book("The Way of Kings", "Fantasy", 1007, 4.7)
};

// ----------------------------------------------------------------------------
// Concept #1: Where — filter (JavaScript: .filter())
// ----------------------------------------------------------------------------
// The lambda `b => b.Genre == "Sci-Fi"` is a predicate: "give me books
// where this is true." JavaScript: `books.filter(b => b.genre === "Sci-Fi")`.
List<Book> sciFi = library.Where(b => b.Genre == "Sci-Fi").ToList();

Console.WriteLine("Sci-Fi books:");
foreach (Book book in sciFi)
{
    Console.WriteLine($"  {book.Title}");
}

// ----------------------------------------------------------------------------
// Concept #2: Select — transform (JavaScript: .map())
// ----------------------------------------------------------------------------
// `Select` projects each element into a new shape. Here: Book → string.
// JavaScript: `books.map(b => b.title)`.
List<string> titles = library.Select(b => b.Title).ToList();
Console.WriteLine($"\nAll titles: {string.Join(", ", titles)}");

// ----------------------------------------------------------------------------
// Concept #3: OrderBy / OrderByDescending — sort (JavaScript: .sort())
// ----------------------------------------------------------------------------
// JavaScript's sort mutates and needs a comparator: `arr.sort((a, b) => a - b)`.
// LINQ's OrderBy takes a KEY SELECTOR and returns a new sorted sequence:
// `library.sort((a, b) => a.pages - b.pages)` ≈ `library.OrderBy(b => b.Pages)`.
List<Book> byPages = library.OrderBy(b => b.Pages).ToList();
Console.WriteLine("\nBy pages (shortest first):");
foreach (Book book in byPages)
{
    Console.WriteLine($"  {book.Pages,4}  {book.Title}");
}

// ----------------------------------------------------------------------------
// Concept #4: Chaining — the LINQ superpower
// ----------------------------------------------------------------------------
// Just like JS: `books.filter(...).map(...).sort(...)`. Each step returns
// a new sequence; the whole chain runs as ONE pass when enumerated.
List<string> topFantasy = library
    .Where(b => b.Genre == "Fantasy")     // filter
    .OrderByDescending(b => b.Rating)     // sort
    .Select(b => $"{b.Title} ({b.Rating})")  // project
    .ToList();                            // RUN the query (materialize)

Console.WriteLine("\nTop fantasy books:");
foreach (string book in topFantasy)
{
    Console.WriteLine($"  {book}");
}

// ----------------------------------------------------------------------------
// Concept #5: Aggregates — Count, Sum, Average, First, Any (JavaScript: ...)
// ----------------------------------------------------------------------------
Console.WriteLine($"\nCount: {library.Count(b => b.Pages > 400)}");        // .filter().length
Console.WriteLine($"Total pages: {library.Sum(b => b.Pages)}");          // .reduce((s, b) => s + b.Pages, 0)
Console.WriteLine($"Average rating: {library.Average(b => b.Rating):F2}"); // .reduce / length
Console.WriteLine($"First sci-fi: {library.First(b => b.Genre == "Sci-Fi").Title}");  // .find()
Console.WriteLine($"Any romance? {library.Any(b => b.Genre == "Romance")}");          // .some()

// FirstOrDefault returns null instead of throwing when nothing matches —
// like .find() returning undefined:
Book? missing = library.FirstOrDefault(b => b.Title == "Dune");
Console.WriteLine($"Dune found? {missing is not null}");

// ----------------------------------------------------------------------------
// Concept #6: Lazy evaluation — the gotcha
// ----------------------------------------------------------------------------
// This query does NOTHING yet — no filtering has happened:
var lazyQuery = library.Where(b => b.Rating > 4.5);
Console.WriteLine("\n(Built a query — nothing ran yet)");

// It runs when you enumerate it:
foreach (Book book in lazyQuery)
{
    Console.WriteLine($"  Rated >4.5: {book.Title}");
}

// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - Where/Select/OrderBy ≈ filter/map/sort
//   - Chains compose; ToList() materializes
//   - Lazy until enumerated
//   - First vs FirstOrDefault, Any vs Count > 0
//
// Next up: Course 3 — Async and Await.
// ============================================================================

// The data type for this demo — a record (Chapter 2, Course 4) with
// positional parameters: constructor, properties, equality, and ToString
// all generated in one line.
record Book(string Title, string Genre, int Pages, double Rating);