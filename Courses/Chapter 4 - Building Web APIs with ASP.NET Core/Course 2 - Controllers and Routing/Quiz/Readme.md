# Course 2 - Controllers and Routing: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of controllers.

## Your task

1. Open `ProductsController.cs` — four action bodies to implement (marked with TODOs); the class, attributes, and signatures are given
2. Read `ProductsControllerTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

## What the tests check

The tests execute each action's result against a fake HTTP context and
verify the **status codes** (200/201/204/400/404) and response bodies:

| Test | What you must implement |
| --- | --- |
| `GetAll_ReturnsProducts` | `Ok(list)` → 200 |
| `GetById_FoundAndNotFound` | Ok vs `NotFound` → 200/404 |
| `Create_AddsProductAndReturns201` | `Created(uri, value)` → 201 + store mutation |
| `Create_RejectsMissingName` | `BadRequest` → 400 |
| `Delete_RemovesAndReturns204` | `NoContent` → 204, NotFound → 404 |
| `GetAll_FiltersByCategory` | Query-string filtering |

## Topics covered

- Attribute routing (`[HttpGet]`, `[HttpPost]`, etc.)
- Model binding
- Returning HTTP status codes

## How to run

```bash
dotnet test
```

The quiz project uses the `Microsoft.NET.Sdk.Web` SDK so it can reference
`ActionResult<T>` and the controller result helpers without starting a
server — the tests execute actions directly against a fake HttpContext.

## Next steps

Once all tests pass, proceed to [Course 3](../Course%203%20-%20Entity%20Framework%20Core%20Basics/Readme.md).