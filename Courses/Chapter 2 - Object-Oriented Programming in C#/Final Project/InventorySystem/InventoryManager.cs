// ============================================================================
// Chapter 2 Final Project — YOUR TASK: fill in the missing code below.
// ============================================================================
// This is the FINAL PROJECT for Chapter 2. It combines everything you've
// learned:
//   - Classes and objects (Course 1)
//   - Inheritance and polymorphism (Course 2)
//   - Interfaces and abstract classes (Course 3)
//   - Records and value types (Course 4)
//
// Each method below is a stub that throws NotImplementedException. Your job
// is to replace each stub with real code so that the tests in
// `InventoryManagerTests.cs` pass.
//
// The data model (abstract InventoryItem class, Electronics and
// PerishableItem derived classes, ICalculable interface, and the
// InventorySummary record) is in `InventoryItem.cs` — read it first.
//
// When you think you're done, run:
//
//     dotnet test
//
// All tests must pass. Good luck!
// ============================================================================

namespace InventorySystem;

public static class InventoryManager
{
    // ----------------------------------------------------------------------------
    // TODO #1: FindItem
    // ----------------------------------------------------------------------------
    // Find and return the item whose Name matches `name`
    // (case-insensitive comparison). Return null if no item matches.
    //
    // Example: FindItem(inventory, "laptop") should find an item named
    // "Laptop".
    //
    // Hint: `List<T>.Find(predicate)` returns the first match or null.
    // ----------------------------------------------------------------------------
    public static InventoryItem? FindItem(List<InventoryItem> inventory, string name)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #2: UpdateQuantity
    // ----------------------------------------------------------------------------
    // Find the item by name (case-insensitive) and set its Quantity to the
    // new value. Return true if the item was found and updated, false if no
    // item with that name exists.
    //
    // Example: UpdateQuantity(inventory, "laptop", 10) sets the Laptop's
    // Quantity to 10 and returns true.
    //
    // Hint: use FindItem, then assign to the item's Quantity property.
    // ----------------------------------------------------------------------------
    public static bool UpdateQuantity(List<InventoryItem> inventory, string name, int quantity)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #3: RemoveItem
    // ----------------------------------------------------------------------------
    // Find the item by name (case-insensitive) and remove it from the list.
    // Return true if the item was found and removed, false otherwise.
    //
    // Hint: use FindItem, then `inventory.Remove(item)`.
    // ----------------------------------------------------------------------------
    public static bool RemoveItem(List<InventoryItem> inventory, string name)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #4: CalculateTotalValue
    // ----------------------------------------------------------------------------
    // Return the total value of the inventory: the sum of each item's
    // CalculateValue() result.
    //
    // Why polymorphism matters here: CalculateValue() is virtual — plain
    // items return Price × Quantity, but a PerishableItem that has expired
    // returns 0. Calling CalculateValue() on the base-type reference runs
    // the derived class's override automatically.
    //
    // Hint: `inventory.Sum(item => item.CalculateValue())`.
    // ----------------------------------------------------------------------------
    public static decimal CalculateTotalValue(List<InventoryItem> inventory)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #5: FilterByType
    // ----------------------------------------------------------------------------
    // Return a new list containing only the items of the specified type.
    // Use `typeof(T)` and pattern/type checking — do NOT modify the
    // original list.
    //
    // Example: FilterByType<Electronics>(inventory) returns only the
    // Electronics items; FilterByType<PerishableItem>(inventory) returns
    // only the PerishableItem items.
    //
    // Hint: `inventory.Where(item => item is T)` — the `is` pattern from
    // Chapter 1, now used with generics.
    // ----------------------------------------------------------------------------
    public static List<InventoryItem> FilterByType<T>(List<InventoryItem> inventory) where T : InventoryItem
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #6: Summarize
    // ----------------------------------------------------------------------------
    // Build an InventorySummary record from the inventory:
    //   - TotalItems: how many items are in the list
    //   - TotalValue: the total value (same as CalculateTotalValue)
    //   - CategoryCount: how many DISTINCT item types are in the list
    //     (e.g., Electronics + PerishableItem = 2 categories;
    //     an empty list has 0 categories)
    //
    // Hint: `inventory.Select(item => item.GetType()).Distinct().Count()`
    // gives the distinct type count.
    // ----------------------------------------------------------------------------
    public static InventorySummary Summarize(List<InventoryItem> inventory)
    {
        throw new NotImplementedException();
    }
}