// ============================================================================
// Chapter 4, Course 3 — Entity Framework Core Basics
// ============================================================================
// EF Core is C#'s ORM — the closest thing in the .NET world to Prisma or
// TypeORM. You describe your data as CLASSES (entities), EF Core builds
// the database tables, and you query with LINQ instead of SQL strings.
//
//   Prisma / TypeORM                     EF Core
//   ----------------                     ------
//   schema prisma {                      public class Blog {
//     Blog Blog[]                          public int Id { get; set; }
//     Post Post[]                        }
//   }
//   new PrismaClient()                   new BlogContext(options)
//   prisma.blog.findMany()               context.Blogs.ToListAsync()
//   prisma migrate dev                   context.Database.EnsureCreated()
//                                          (or migrations: dotnet ef)
//
// This example uses SQLite — a file-based database, so everything runs
// offline with no server to install (course rule). The database file is
// created next to the executable on first run.
//
// The entity classes and DbContext are at the BOTTOM of this file —
// top-level statements must come first (the rule from Chapter 2).
// Run with `dotnet run`.
// ============================================================================

using Microsoft.EntityFrameworkCore;

// ----------------------------------------------------------------------------
// Demo: create, query, update — the classic ORM workflow
// ----------------------------------------------------------------------------

// EnsureCreated makes the database file + tables from the model.
// (Real projects use MIGRATIONS instead — `dotnet ef migrations add`.
// EnsureCreated is the quick-start path, like `prisma db push`.)
using BlogContext context = new();
context.Database.EnsureCreated();

// Clear any data from previous runs so the demo is repeatable:
context.RemoveRange(context.Blogs);
context.SaveChanges();

// ----------------------------------------------------------------------------
// Concept #3: Create — add entities and SaveChanges
// ----------------------------------------------------------------------------
// EF Core tracks entity state. Add() marks them "added"; SaveChanges()
// translates everything into INSERT statements — one round trip.
// Like prisma.blog.create({ posts: { create: [...] } }).
Blog blog = new()
{
    Name = "My Dev Blog",
    Url = "https://example.com",
    Posts =
    [
        new Post { Title = "Hello World", Content = "First post!", PublishedAt = DateTime.UtcNow.AddDays(-10) },
        new Post { Title = "EF Core Basics", Content = "ORMs are great.", PublishedAt = DateTime.UtcNow.AddDays(-5) },
        new Post { Title = "Draft Ideas", Content = "Not published yet.", PublishedAt = DateTime.UtcNow }
    ]
};

Blog secondBlog = new()
{
    Name = "Side Project Notes",
    Url = "https://notes.example.com",
    Posts =
    [
        new Post { Title = "Weekend Hack", Content = "Built something small.", PublishedAt = DateTime.UtcNow.AddDays(-2) }
    ]
};

context.Blogs.AddRange(blog, secondBlog);
int rowsWritten = context.SaveChanges();
Console.WriteLine($"Inserted {rowsWritten} rows (2 blogs + 4 posts)");

// ----------------------------------------------------------------------------
// Concept #4: Query — LINQ against your entities
// ----------------------------------------------------------------------------
// This is where EF Core shines for JS developers: the SAME LINQ you learned
// in Chapter 3, but translated to SQL automatically.
//
// ToList() executes the query (lazy until enumerated — Chapter 3 recap).
List<Blog> allBlogs = context.Blogs
    .Include(b => b.Posts)          // JOIN: load related posts (like Prisma's include)
    .OrderBy(b => b.Name)
    .ToList();

Console.WriteLine("\nAll blogs:");
foreach (Blog b in allBlogs)
{
    Console.WriteLine($"  {b.Name} ({b.Posts.Count} posts)");
    foreach (Post p in b.Posts)
    {
        Console.WriteLine($"    - {p.Title}");
    }
}

// Filtering, projection, aggregation — all translated to SQL:
var recentPosts = context.Posts
    .Where(p => p.PublishedAt > DateTime.UtcNow.AddDays(-7))
    .OrderByDescending(p => p.PublishedAt)
    .Select(p => new { p.Title, p.BlogId })   // projection: only what you need
    .ToList();

Console.WriteLine($"\nPosts from the last week: {recentPosts.Count}");

int totalPosts = context.Posts.Count();       // SELECT COUNT(*) FROM Posts
double avgTitleLength = context.Posts.Average(p => p.Title.Length);
Console.WriteLine($"Total posts: {totalPosts}, average title length: {avgTitleLength:F1}");

// ----------------------------------------------------------------------------
// Concept #5: Update and Delete — tracked entities
// ----------------------------------------------------------------------------
// EF Core tracks changes: modify a fetched entity, SaveChanges, done.
// Like prisma.blog.update({ where: { id }, data: {...} }).
Blog? myBlog = context.Blogs.FirstOrDefault(b => b.Name == "My Dev Blog");
if (myBlog is not null)
{
    myBlog.Url = "https://mydevblog.example.com";   // mark modified
    context.SaveChanges();                           // UPDATE ... WHERE Id = ...
    Console.WriteLine($"\nUpdated URL to {myBlog.Url}");
}

// Delete: remove the entity, SaveChanges → DELETE statement.
Post? draft = context.Posts.FirstOrDefault(p => p.Title == "Draft Ideas");
if (draft is not null)
{
    context.Posts.Remove(draft);
    context.SaveChanges();
    Console.WriteLine($"Deleted draft post; {context.Posts.Count()} posts remain");
}

// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - Entity classes → tables; DbSet<T> → queryable table
//   - DbContext → session; SaveChanges → flush to SQL
//   - LINQ queries → SQL (lazy until ToList/Count/etc.)
//   - Include() → eager-load relations (JOIN)
//   - EnsureCreated for quick starts; migrations for real projects
//
// Next up: Course 4 — Middleware and Dependency Injection.
// ============================================================================
// Type definitions (after top-level statements)
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1: Entity models — classes that map to tables
// ----------------------------------------------------------------------------
// Each public class with a public DbSet property becomes a TABLE.
// By convention, EF Core uses the class's `Id` (or "<ClassName>Id") as the
// primary key — no annotations needed for the simple case.
//
// The relationship: one Blog has many Posts. In C# you express it with
// navigation properties (List<Post> on Blog, Blog on Post) — like Prisma's
// relations, but plain C#.
public class Blog
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";

    // Navigation property: the "many" side of the relationship.
    // Like Prisma's `posts Post[]`.
    public List<Post> Posts { get; set; } = new();
}

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime PublishedAt { get; set; }

    // The foreign key + navigation property back to the parent:
    public int BlogId { get; set; }
    public Blog Blog { get; set; } = null!;   // null! = "EF sets this for me"
}

// ----------------------------------------------------------------------------
// Concept #2: DbContext — your database session
// ----------------------------------------------------------------------------
// One context per unit of work. Each DbSet<T> is a table you can query.
// Compare: Prisma Client instance, or a TypeORM DataSource.
public class BlogContext : DbContext
{
    public DbSet<Blog> Blogs => Set<Blog>();
    public DbSet<Post> Posts => Set<Post>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        // SQLite file next to the executable:
        => options.UseSqlite($"Data Source={Path.Combine(AppContext.BaseDirectory, "blog.db")}");
}