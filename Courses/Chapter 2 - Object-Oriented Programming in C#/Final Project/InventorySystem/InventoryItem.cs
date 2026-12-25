// ============================================================================
// Chapter 2 Final Project — InventoryItem.cs
// ============================================================================
// The abstract base class for everything in the inventory.
//
// Concepts demonstrated:
//   - abstract class: can't be instantiated, forces subclasses to implement
//   - abstract method: GetDescription() has NO body here
//   - interface: ICalculable gives every item a CalculateValue() contract
//   - properties with different access levels (get; init; vs get; set;)
// ============================================================================

namespace InventorySystem;

// ----------------------------------------------------------------------------
// The interface — "can DO": every calculable thing can compute its value.
// ----------------------------------------------------------------------------
public interface ICalculable
{
    decimal CalculateValue();
}

// ----------------------------------------------------------------------------
// The abstract base class — "IS a" partial template.
// ----------------------------------------------------------------------------
public abstract class InventoryItem : ICalculable
{
    public string Name { get; init; } = "";     // init-only: set at creation
    public decimal Price { get; set; }          // price can change (sales!)
    public int Quantity { get; set; }           // stock level changes often

    protected InventoryItem(string name, decimal price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    // Abstract: every derived class MUST provide its own description.
    public abstract string GetDescription();

    // Virtual with a default: price × quantity. Subclasses MAY override.
    public virtual decimal CalculateValue()
    {
        return Price * Quantity;
    }
}

// ----------------------------------------------------------------------------
// First derived class: Electronics.
// ----------------------------------------------------------------------------
public class Electronics : InventoryItem
{
    public string Warranty { get; init; } = "";

    public Electronics(string name, decimal price, int quantity, string warranty)
        : base(name, price, quantity)
    {
        Warranty = warranty;
    }

    public override string GetDescription()
    {
        return $"[Electronics] {Name} — ${Price:F2} x{Quantity} (warranty: {Warranty})";
    }
}

// ----------------------------------------------------------------------------
// Second derived class: PerishableItem — with an extra twist.
// ----------------------------------------------------------------------------
public class PerishableItem : InventoryItem
{
    public DateOnly ExpirationDate { get; init; }

    public PerishableItem(string name, decimal price, int quantity, DateOnly expirationDate)
        : base(name, price, quantity)
    {
        ExpirationDate = expirationDate;
    }

    public override string GetDescription()
    {
        return $"[Perishable] {Name} — ${Price:F2} x{Quantity} (expires {ExpirationDate:MMM dd, yyyy})";
    }

    // Override the interface method: perishables lose value as they age.
    // (Simplified: 10% off per year since the expiration date passed —
    // here we just demonstrate polymorphic overriding.)
    public override decimal CalculateValue()
    {
        // DateOnly has no subtraction operators — convert to DateTime
        // (which does support the - operator, yielding a TimeSpan).
        int daysUntilExpiry = (ExpirationDate.ToDateTime(TimeOnly.MinValue)
            - DateTime.Today).Days;

        if (daysUntilExpiry < 0)
        {
            return 0m;   // expired: worthless
        }

        // Fresh stock keeps full value; this demonstrates the override.
        return base.CalculateValue();
    }
}

// ----------------------------------------------------------------------------
// A record: immutable data carrier for the inventory summary.
// Value equality means two summaries with the same numbers are == equal.
// ----------------------------------------------------------------------------
public record InventorySummary(int TotalItems, decimal TotalValue, int CategoryCount)
{
    public override string ToString()
        => $"{TotalItems} items, ${TotalValue:F2} total value, {CategoryCount} categories";
}