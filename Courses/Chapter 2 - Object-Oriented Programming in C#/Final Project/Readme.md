# Chapter 2 Final Project - Inventory System

## Project overview

Build a console-based **Inventory System** that demonstrates object-oriented programming in C#:

- Classes and objects
- Inheritance and polymorphism
- Interfaces and abstract classes
- Records and value types

## What the application does

The Inventory System manages a collection of inventory items (products). It supports:

1. **Add** a new item (with name, price, quantity)
2. **List** all items with their details
3. **Update** an item's quantity
4. **Remove** an item
5. **Calculate** total inventory value
6. **Filter** items by category (using inheritance)

## Requirements

### Data model

- An abstract base class `InventoryItem` with:
  - Name (string)
  - Price (decimal)
  - Quantity (int)
  - A `GetDescription()` abstract method

- At least two derived classes (e.g., `PerishableItem`, `Electronics`) that:
  - Override `GetDescription()` to add category-specific info
  - May have additional properties (e.g., `ExpirationDate` for perishables)

- A `record` type for `InventorySummary` (total items, total value, categories)

- An `ICalculable` interface with a `CalculateValue()` method

### Features

1. **Add Item**
   - Prompt for item details
   - Add to a `List<InventoryItem>`

2. **List Items**
   - Display all items using polymorphism (call `GetDescription()` on each)

3. **Update Quantity**
   - Prompt for item name and new quantity
   - Find and update the item

4. **Remove Item**
   - Prompt for item name
   - Remove from the list

5. **Calculate Total Value**
   - Use LINQ to sum `Price * Quantity` for all items

6. **Filter by Category**
   - Use pattern matching or type checking to filter by derived class

## Starter code

This folder should contain:

- A console project scaffolded with `dotnet new console`
- Class files for `InventoryItem`, derived classes, and any records
- `Program.cs` with the main application loop

## How to run

```bash
dotnet run
```

## Learning objectives

By completing this project, you will have practiced:

- Creating class hierarchies with inheritance
- Using abstract classes and interfaces
- Polymorphism (calling methods on base type references)
- Records for immutable data
- LINQ for querying collections

## Next steps

After completing this project, you are ready for [Chapter 3 - Advanced C# Concepts](../Chapter%203%20-%20Advanced%20C%23%20Concepts/Readme.md).