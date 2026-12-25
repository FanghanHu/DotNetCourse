// ============================================================================
// YOUR TASK: complete the BankAccount class below.
// ============================================================================
// Each TODO describes what to write. The tests in `BankAccountTests.cs`
// define the exact expected behavior.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

public class BankAccount
{
    // TODO #1: Replace the stub below with a public property `Owner` of type
    // `string` with BOTH a getter and a setter (Test 6 uses an object
    // initializer on it).
    public string Owner { get; set; } = "";

    // TODO #2: Replace the stub below with a public property `Balance` of
    // type `decimal` with a getter and a setter. (`decimal` is C#'s money
    // type — precise for currency, unlike `double`.)
    public decimal Balance { get; set; }

    // ----------------------------------------------------------------------------
    // The constructors are given — they set Owner and Balance and show you the
    // pattern for the rest of the class.
    public BankAccount(decimal initialBalance)
        : this("Unknown", initialBalance)
    {
    }

    public BankAccount(string owner, decimal initialBalance)
    {
        Owner = owner;
        Balance = initialBalance;
    }

    // TODO #3: Implement Deposit(decimal amount) — add `amount` to Balance.
    // Returns nothing (void).
    public void Deposit(decimal amount)
    {
        throw new NotImplementedException();
    }

    // TODO #4: Implement Withdraw(decimal amount) — subtract `amount` from
    // Balance and return true. (This account intentionally allows a negative
    // balance so IsOverdrawn has something to detect.)
    public bool Withdraw(decimal amount)
    {
        throw new NotImplementedException();
    }

    // TODO #5: Replace the stub below with a computed, read-only property
    // `IsOverdrawn` (bool) that returns true when Balance is negative. Use
    // an expression-bodied member: `public bool IsOverdrawn => ...;`
    public bool IsOverdrawn => false;

    // TODO #6: Implement Statement() — return a string like "Alice: $100.00"
    // (Owner, colon, space, balance formatted with 2 decimals and a $ sign).
    // Hint: string interpolation with a format specifier: `$"{Balance:F2}"`.
    public string Statement()
    {
        throw new NotImplementedException();
    }
}