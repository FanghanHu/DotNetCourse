# Course 4 - Middleware and Dependency Injection: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of middleware and DI.

## Your task

1. Open `MiddlewareStack.cs` — implement two middleware functions and the DI registration (marked with TODOs)
2. Read `MiddlewareTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

## What the tests check

The tests build a real middleware chain in memory (no server) and run
requests through it, plus exercise the DI container directly:

| Test | What you must implement |
| --- | --- |
| `AddHeader_SetsHeader` | Response header + `await next()` |
| `BlockBot_BlocksBotUserAgents` | Short-circuiting middleware (403 vs pass-through) |
| `ConfigureServices_RegistersSingleton` | `AddSingleton` — same instance every resolution |
| `ConfigureServices_RegistersTransient` | `AddTransient` — new instance every resolution |
| `ConstructorInjection_ReceivesRegisteredService` | Container wires constructor dependencies |
| `Pipeline_RunsInRegistrationOrder` | Chain executes in order, "after" code in reverse |

## Topics covered

- Registering services with DI
- Constructor injection
- Writing middleware

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, build the [Chapter Final Project](../Final%20Project/Readme.md).