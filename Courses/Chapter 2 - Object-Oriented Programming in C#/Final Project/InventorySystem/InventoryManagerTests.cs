// ============================================================================
// Chapter 2 Final Project — Inventory Manager Tests
// ============================================================================
// These tests verify that your InventoryManager methods work correctly.
// Do NOT modify this file — only fill in the stubs in `InventoryManager.cs`.
//
// Run the tests with:
//     dotnet test
//
// Each test corresponds to one TODO in InventoryManager.cs. Read the test
// to understand what the method should do, then implement it.
// ============================================================================

namespace InventorySystem.Tests;

public class InventoryManagerTests
{
    // A small inventory used by most tests:
    //   Laptop (Electronics, $999.99 × 5)
    //   Mouse (Electronics, $24.99 × 50)
    //   Milk (Perishable, $3.49 × 12, not expired)
    private static List<InventoryItem> BuildTestInventory() => new()
    {
        new Electronics("Laptop", 999.99m, 5, "2 years"),
        new Electronics("Mouse", 24.99m, 50, "1 year"),
        new PerishableItem("Milk", 3.49m, 12, DateOnly.FromDateTime(DateTime.Today).AddDays(5))
    };

    // ----------------------------------------------------------------------------
    // Test 1: FindItem
    // ----------------------------------------------------------------------------
    // FindItem should locate an item by name, case-insensitively, and return
    // null when nothing matches.
    [Fact]
    public void FindItem_FindsItemByNameCaseInsensitive()
    {
        List<InventoryItem> inventory = BuildTestInventory();

        InventoryItem? found = InventoryManager.FindItem(inventory, "laptop");

        Assert.NotNull(found);
        Assert.Equal("Laptop", found.Name);
        Assert.IsType<Electronics>(found);

        // Case doesn't matter, and neither does exact spacing
        Assert.NotNull(InventoryManager.FindItem(inventory, "LAPTOP"));

        // Unknown name → null
        Assert.Null(InventoryManager.FindItem(inventory, "Keyboard"));
    }

    // ----------------------------------------------------------------------------
    // Test 2: UpdateQuantity
    // ----------------------------------------------------------------------------
    // UpdateQuantity should set the item's Quantity and return true when the
    // item exists, false otherwise.
    [Fact]
    public void UpdateQuantity_UpdatesExistingItem()
    {
        List<InventoryItem> inventory = BuildTestInventory();

        bool result = InventoryManager.UpdateQuantity(inventory, "mouse", 100);

        Assert.True(result);
        InventoryItem? mouse = InventoryManager.FindItem(inventory, "Mouse");
        Assert.NotNull(mouse);
        Assert.Equal(100, mouse.Quantity);

        // Unknown item → false, nothing changed
        Assert.False(InventoryManager.UpdateQuantity(inventory, "Monitor", 5));
        InventoryItem? mouseAfter = InventoryManager.FindItem(inventory, "Mouse");
        Assert.NotNull(mouseAfter);
        Assert.Equal(100, mouseAfter.Quantity);
    }

    // ----------------------------------------------------------------------------
    // Test 3: RemoveItem
    // ----------------------------------------------------------------------------
    // RemoveItem should remove the named item from the list and return true,
    // or return false for an unknown name.
    [Fact]
    public void RemoveItem_RemovesNamedItem()
    {
        List<InventoryItem> inventory = BuildTestInventory();

        bool result = InventoryManager.RemoveItem(inventory, "milk");

        Assert.True(result);
        Assert.Equal(2, inventory.Count);
        Assert.Null(InventoryManager.FindItem(inventory, "Milk"));

        // Unknown item → false, list unchanged
        Assert.False(InventoryManager.RemoveItem(inventory, "Milk"));
        Assert.Equal(2, inventory.Count);
    }

    // ----------------------------------------------------------------------------
    // Test 4: CalculateTotalValue (polymorphism!)
    // ----------------------------------------------------------------------------
    // CalculateTotalValue must sum Price × Quantity for each item — using
    // each item's OVERRIDDEN CalculateValue(). An expired PerishableItem
    // contributes 0.
    [Fact]
    public void CalculateTotalValue_SumsPolymorphicValues()
    {
        List<InventoryItem> inventory = new()
        {
            new Electronics("Laptop", 999.99m, 5, "2 years"),      // 4999.95
            new PerishableItem("Milk", 3.49m, 12,
                DateOnly.FromDateTime(DateTime.Today).AddDays(5)), // 41.88
            new PerishableItem("Bread", 2.99m, 8,
                DateOnly.FromDateTime(DateTime.Today).AddDays(-1)) // expired → 0
        };

        // 999.99 × 5 + 3.49 × 12 + 0 = 4999.95 + 41.88 = 5041.83
        Assert.Equal(5041.83m, InventoryManager.CalculateTotalValue(inventory));

        // Empty inventory → 0
        Assert.Equal(0m, InventoryManager.CalculateTotalValue(new List<InventoryItem>()));
    }

    // ----------------------------------------------------------------------------
    // Test 5: FilterByType (generics + type patterns)
    // ----------------------------------------------------------------------------
    // FilterByType<T> should return only items of type T, leaving the
    // original list untouched.
    [Fact]
    public void FilterByType_ReturnsOnlyMatchingType()
    {
        List<InventoryItem> inventory = BuildTestInventory();

        List<InventoryItem> electronics = InventoryManager.FilterByType<Electronics>(inventory);
        Assert.Equal(2, electronics.Count);
        Assert.All(electronics, item => Assert.IsType<Electronics>(item));

        List<InventoryItem> perishables = InventoryManager.FilterByType<PerishableItem>(inventory);
        Assert.Single(perishables);
        Assert.Equal("Milk", perishables[0].Name);

        // Original list unchanged
        Assert.Equal(3, inventory.Count);
    }

    // ----------------------------------------------------------------------------
    // Test 6: Summarize (records + LINQ)
    // ----------------------------------------------------------------------------
    // Summarize should build an InventorySummary record with the item count,
    // total value, and the number of DISTINCT item types.
    [Fact]
    public void Summarize_BuildsCorrectSummaryRecord()
    {
        List<InventoryItem> inventory = BuildTestInventory();

        InventorySummary summary = InventoryManager.Summarize(inventory);

        // Records have value equality — the test can compare field by field
        // (or you could compare whole records if you built an expected one).
        Assert.Equal(3, summary.TotalItems);
        // 999.99×5 + 24.99×50 + 3.49×12 = 4999.95 + 1249.50 + 41.88 = 6291.33
        Assert.Equal(6291.33m, summary.TotalValue);
        Assert.Equal(2, summary.CategoryCount);   // Electronics + Perishable

        // Empty inventory → zeros
        InventorySummary empty = InventoryManager.Summarize(new List<InventoryItem>());
        Assert.Equal(0, empty.TotalItems);
        Assert.Equal(0m, empty.TotalValue);
        Assert.Equal(0, empty.CategoryCount);
    }
}