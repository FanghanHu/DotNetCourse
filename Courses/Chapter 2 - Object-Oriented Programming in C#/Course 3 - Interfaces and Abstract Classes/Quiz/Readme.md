# Course 3 - Interfaces and Abstract Classes: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of interfaces and abstract classes.

## Your task

1. Open `Notifications.cs` — the `INotifier` interface and `NotifierBase` abstract class are given; complete the four notifier classes following the TODOs
2. Read `NotificationTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `Notifiers_ImplementInterface` | `: INotifier` implementation |
| `NotifyAll_SendsThroughEveryNotifier` | Polymorphism through an interface list |
| `AbstractBase_ProvidesSharedBehavior` | Inherited concrete member (`Format`) |
| `AbstractMember_IsOverriddenBySubclass` | `abstract` + `override` |
| `EmailNotifier_CombinesBaseAndInterface` | Class extending base AND implementing interface |
| `PushNotifier_FollowsTheContract` | A new implementation of the same contract |

## Topics covered

- Defining and implementing interfaces
- Abstract classes and abstract methods
- When to use each

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, proceed to [Course 4](../Course%204%20-%20Records%20and%20Value%20Types/Readme.md).