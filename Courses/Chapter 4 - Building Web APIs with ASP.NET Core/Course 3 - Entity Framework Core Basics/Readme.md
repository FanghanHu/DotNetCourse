# Course 3 - Entity Framework Core Basics

## What this course teaches

Entity Framework Core (EF Core) is C#'s ORM (Object-Relational Mapper). It's similar to Prisma or TypeORM in the JavaScript ecosystem. This course covers defining models, using migrations, and querying databases.

By the end of this course, you will:

- Define entity models (classes that map to database tables)
- Create a `DbContext` to interact with the database
- Use migrations to create and update the database schema
- Query data with LINQ

## Key concepts

| Concept | Prisma/TypeORM equivalent | Notes |
| --- | --- | --- |
| `DbContext` | Prisma Client / TypeORM DataSource | Manages database connections |
| `DbSet<T>` | Model / Entity | Represents a table |
| Migrations | `prisma migrate` / TypeORM migrations | Schema changes |
| LINQ queries | Prisma queries / TypeORM query builder | Type-safe queries |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. Defining a simple model (`Blog`, `Post`)
2. Creating a `DbContext`
3. Using migrations to create the database
4. Querying data with LINQ

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Define models and contexts
- Query data

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 2](../Course%202%20-%20Controllers%20and%20Routing/Readme.md)
- Basic SQL knowledge helpful but not required

## Next steps

After completing this course, move on to [Course 4 - Middleware and Dependency Injection](../Course%204%20-%20Middleware%20and%20Dependency%20Injection/Readme.md).