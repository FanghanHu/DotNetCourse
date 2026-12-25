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

This folder contains a complete reference solution:

- `InventorySystem/` — a console project scaffolded with `dotnet new console`
- `InventorySystem/InventoryItem.cs` — the abstract base class, `ICalculable` interface, two derived classes (`Electronics`, `PerishableItem`), and the `InventorySummary` record
- `InventorySystem/Program.cs` — the menu loop with one helper per feature

> **Tip:** Try building it yourself from the Requirements section above before
> comparing with the reference solution. Every file is heavily commented and
> maps back to a course in this chapter.

## How to run

```bash
cd InventorySystem
dotnet run
```

The app seeds four items (two Electronics, two Perishables) so you can try
listing, summarizing, and filtering immediately. Then add your own items,
update quantities, and remove items.

### Sample session

```
=== Inventory System ===
1. Add item
2. List items
...
Choice: 2
[Electronics] Laptop — $999.99 x5 (warranty: 2 years)
[Perishable] Milk — $3.49 x12 (expires Dec 30, 2026)

Choice: 5
Summary: 4 items, $6315.25 total value, 2 categories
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