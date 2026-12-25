// ============================================================================
// Chapter 2 Final Project — Inventory System (Program.cs)
// ============================================================================
// A console app combining everything from Chapter 2:
//   - Abstract class + derived classes (Course 1 & 2)
//   - Interface + polymorphism (Course 2 & 3)
//   - Record for immutable summary data (Course 4)
//   - LINQ for querying (preview of Chapter 3)
//
// Read InventoryItem.cs first — it holds the data model. This file is the
// menu loop and the operations.
// ============================================================================

using InventorySystem;

// The in-memory inventory. Note the type: List<InventoryItem> — the BASE
// class. Every derived item fits here; that's inheritance at work.
List<InventoryItem> inventory = new List<InventoryItem>
{
    // Seed data so the app is interesting immediately:
    new Electronics("Laptop", 999.99m, 5, "2 years"),
    new Electronics("Mouse", 24.99m, 50, "1 year"),
    new PerishableItem("Milk", 3.49m, 12, DateOnly.FromDateTime(DateTime.Today).AddDays(5)),
    new PerishableItem("Bread", 2.99m, 8, DateOnly.FromDateTime(DateTime.Today).AddDays(2))
};

while (true)
{
    ShowMenu();
    string? choice = Console.ReadLine();

    switch (choice?.Trim())
    {
        case "1":
            AddItem(inventory);
            break;
        case "2":
            ListItems(inventory);
            break;
        case "3":
            UpdateQuantity(inventory);
            break;
        case "4":
            RemoveItem(inventory);
            break;
        case "5":
            ShowSummary(inventory);
            break;
        case "6":
            FilterByCategory(inventory);
            break;
        case "7":
            Console.WriteLine("Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid choice — pick 1-7.");
            break;
    }

    Console.WriteLine();
}

// ----------------------------------------------------------------------------
// Menu helpers
// ----------------------------------------------------------------------------

void ShowMenu()
{
    Console.WriteLine("=== Inventory System ===");
    Console.WriteLine("1. Add item");
    Console.WriteLine("2. List items");
    Console.WriteLine("3. Update quantity");
    Console.WriteLine("4. Remove item");
    Console.WriteLine("5. Show summary");
    Console.WriteLine("6. Filter by category");
    Console.WriteLine("7. Exit");
    Console.Write("Choice: ");
}

void AddItem(List<InventoryItem> inventory)
{
    Console.Write("Item name: ");
    string? name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Name cannot be empty.");
        return;
    }

    Console.Write("Price: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
    {
        Console.WriteLine("Invalid price.");
        return;
    }

    Console.Write("Quantity: ");
    if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 0)
    {
        Console.WriteLine("Invalid quantity.");
        return;
    }

    Console.WriteLine("Category: 1 = Electronics, 2 = Perishable");
    string? category = Console.ReadLine()?.Trim();

    if (category == "2")
    {
        Console.Write("Expiration date (yyyy-mm-dd): ");
        if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly expiry))
        {
            Console.WriteLine("Invalid date — defaulting to today + 7 days.");
            expiry = DateOnly.FromDateTime(DateTime.Today).AddDays(7);
        }
        inventory.Add(new PerishableItem(name.Trim(), price, quantity, expiry));
    }
    else
    {
        Console.Write("Warranty (e.g. '1 year'): ");
        string? warranty = Console.ReadLine();
        inventory.Add(new Electronics(name.Trim(), price, quantity, warranty?.Trim() ?? "none"));
    }

    Console.WriteLine($"Added: {name}");
}

void ListItems(List<InventoryItem> inventory)
{
    if (inventory.Count == 0)
    {
        Console.WriteLine("Inventory is empty.");
        return;
    }

    // POLYMORPHISM: the loop type is InventoryItem, but each call to
    // GetDescription() runs the DERIVED class's override. One line of code,
    // every category described its own way.
    foreach (InventoryItem item in inventory)
    {
        Console.WriteLine(item.GetDescription());
    }
}

void UpdateQuantity(List<InventoryItem> inventory)
{
    Console.Write("Item name: ");
    string? name = Console.ReadLine()?.Trim();

    InventoryItem? item = inventory.Find(i =>
        i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    if (item is null)
    {
        Console.WriteLine($"No item named '{name}'.");
        return;
    }

    Console.Write($"New quantity for {item.Name}: ");
    if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 0)
    {
        Console.WriteLine("Invalid quantity.");
        return;
    }

    item.Quantity = quantity;
    Console.WriteLine($"Updated {item.Name} to {quantity} units.");
}

void RemoveItem(List<InventoryItem> inventory)
{
    Console.Write("Item name to remove: ");
    string? name = Console.ReadLine()?.Trim();

    InventoryItem? item = inventory.Find(i =>
        i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    if (item is null)
    {
        Console.WriteLine($"No item named '{name}'.");
        return;
    }

    inventory.Remove(item);
    Console.WriteLine($"Removed: {item.Name}");
}

void ShowSummary(List<InventoryItem> inventory)
{
    // LINQ preview (Chapter 3 goes deeper): Sum aggregates a sequence.
    decimal totalValue = inventory.Sum(item => item.CalculateValue());

    // Distinct by runtime type gives us the category count.
    int categoryCount = inventory
        .Select(item => item.GetType())
        .Distinct()
        .Count();

    // The record: immutable, value-compared, generated ToString overridden.
    InventorySummary summary = new InventorySummary(inventory.Count, totalValue, categoryCount);

    Console.WriteLine($"Summary: {summary}");
}

void FilterByCategory(List<InventoryItem> inventory)
{
    Console.WriteLine("Category: 1 = Electronics, 2 = Perishable");
    string? category = Console.ReadLine()?.Trim();

    // PATTERN MATCHING on type: `is Electronics e` checks AND casts in one
    // step — the `is` pattern from Chapter 1, Course 3, now on classes.
    IEnumerable<InventoryItem> filtered = category switch
    {
        "1" => inventory.Where(item => item is Electronics),
        "2" => inventory.Where(item => item is PerishableItem),
        _ => Enumerable.Empty<InventoryItem>()
    };

    List<InventoryItem> matches = filtered.ToList();

    if (matches.Count == 0)
    {
        Console.WriteLine("No matching items (or invalid category).");
        return;
    }

    foreach (InventoryItem item in matches)
    {
        Console.WriteLine(item.GetDescription());
    }
}