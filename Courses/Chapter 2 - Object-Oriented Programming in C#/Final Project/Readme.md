# Chapter 2 Final Project - Inventory System Quiz

## Project overview

This is the **final test** for Chapter 2. It combines everything you've learned:

- Classes and objects (Course 1)
- Inheritance and polymorphism (Course 2)
- Interfaces and abstract classes (Course 3)
- Records and value types (Course 4)

Instead of building a console app from scratch, you'll fill in the missing code for an **Inventory System** — a set of methods that manage a collection of inventory items using inheritance, interfaces, and records. Your job is to make the tests pass.

## How it works

This project uses a **test-driven** approach:

1. **Read the tests** in `InventoryManagerTests.cs` to understand what each method should do
2. **Fill in the stubs** in `InventoryManager.cs` — each method currently throws `NotImplementedException`
3. **Run the tests** with `dotnet test` to check your work
4. **Repeat** until all tests pass

The data model (abstract `InventoryItem` class, `Electronics` and `PerishableItem` derived classes, the `ICalculable` interface, and the `InventorySummary` record) is already defined in `InventoryItem.cs` — read it first so you know what's available.

## Requirements

### Data model (already provided)

- An abstract base class `InventoryItem` with `Name`, `Price`, `Quantity`, and an abstract `GetDescription()` method
- Two derived classes: `Electronics` (with `Warranty`) and `PerishableItem` (with `ExpirationDate`, overriding `CalculateValue()` to return 0 when expired)
- An `ICalculable` interface with `CalculateValue()`
- An `InventorySummary` record (`TotalItems`, `TotalValue`, `CategoryCount`)

### Methods to implement

1. **FindItem** — find an item by name (case-insensitive), or return `null`
2. **UpdateQuantity** — set an item's quantity by name; return `true` if found
3. **RemoveItem** — remove an item by name; return `true` if found
4. **CalculateTotalValue** — sum each item's `CalculateValue()` (polymorphism!)
5. **FilterByType\<T\>** — return a new list containing only items of type `T`
6. **Summarize** — build an `InventorySummary` record with counts, total value, and distinct category count

## Files

- `InventorySystem/InventoryItem.cs` — the data model (read this first!)
- `InventorySystem/InventoryManager.cs` — **your task**: fill in the stub methods
- `InventorySystem/InventoryManagerTests.cs` — the tests that verify your work (don't modify!)

## How to run the tests

```bash
cd InventorySystem
dotnet test
```

All six tests must pass. The tests will fail with `NotImplementedException` until you fill in the stubs.

## Learning objectives

By completing this project, you will have practiced:

- Using class hierarchies with inheritance
- Polymorphism (calling overridden methods on base type references)
- Generics with type constraints and type patterns
- Records for immutable summary data
- LINQ for querying collections

## Next steps

After completing this project, you are ready for [Chapter 3 - Advanced C# Concepts](../Chapter%203%20-%20Advanced%20C%23%20Concepts/Readme.md).