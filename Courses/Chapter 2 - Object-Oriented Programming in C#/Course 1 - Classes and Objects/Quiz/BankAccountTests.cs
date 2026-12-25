// ============================================================================
// Chapter 2, Course 1 Quiz — Classes and Objects
// ============================================================================
// Your job: implement the stubbed items in `BankAccount.cs` so that the
// tests below pass. Run `dotnet test` after each change to check your work.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `BankAccount.cs`.
// ============================================================================

namespace Quiz;

public class BankAccountTests
{
    // ----------------------------------------------------------------------------
    // Test 1: Constructor sets initial state
    // ----------------------------------------------------------------------------
    // A new BankAccount("Alice", 100) must have Owner "Alice", Balance 100,
    // and IsOverdrawn false.
    [Fact]
    public void Constructor_SetsInitialState()
    {
        BankAccount account = new BankAccount("Alice", 100);

        Assert.Equal("Alice", account.Owner);
        Assert.Equal(100m, account.Balance);
        Assert.False(account.IsOverdrawn);
    }

    // ----------------------------------------------------------------------------
    // Test 2: Deposit increases the balance
    // ----------------------------------------------------------------------------
    // Deposit(amount) must add to the balance. Deposit returns nothing.
    [Fact]
    public void Deposit_IncreasesBalance()
    {
        BankAccount account = new BankAccount("Bob", 50);
        account.Deposit(25);

        Assert.Equal(75m, account.Balance);
    }

    // ----------------------------------------------------------------------------
    // Test 3: Withdraw decreases the balance
    // ----------------------------------------------------------------------------
    // Withdraw(amount) must subtract from the balance and return true.
    // (Real banks block overdrafts; this account intentionally allows them
    // so we can observe the IsOverdrawn property at work.)
    [Fact]
    public void Withdraw_DecreasesBalanceAndReturnsTrue()
    {
        BankAccount account = new BankAccount("Carol", 100);

        Assert.True(account.Withdraw(30));
        Assert.Equal(70m, account.Balance);

        Assert.True(account.Withdraw(100));    // allows going negative
        Assert.Equal(-30m, account.Balance);
    }

    // ----------------------------------------------------------------------------
    // Test 4: Computed (read-only) property
    // ----------------------------------------------------------------------------
    // IsOverdrawn must be true when Balance is negative, false otherwise.
    // It should have NO setter — only a getter (computed property).
    [Fact]
    public void IsOverdrawn_ReflectsBalance()
    {
        BankAccount account = new BankAccount("Dan", 10);
        Assert.False(account.IsOverdrawn);

        account.Withdraw(20);   // balance becomes -10
        Assert.True(account.IsOverdrawn);
    }

    // ----------------------------------------------------------------------------
    // Test 5: A method that uses string interpolation
    // ----------------------------------------------------------------------------
    // Statement() must return e.g. "Alice: $100.00" — owner, colon, space,
    // then the balance formatted with two decimal places and a $ sign.
    [Fact]
    public void Statement_FormatsBalance()
    {
        BankAccount account = new BankAccount("Alice", 100);

        Assert.Equal("Alice: $100.00", account.Statement());

        account.Deposit(0.5m);
        Assert.Equal("Alice: $100.50", account.Statement());
    }

    // ----------------------------------------------------------------------------
    // Test 6: Object initializer support
    // ----------------------------------------------------------------------------
    // The tests above construct with `new BankAccount(owner, balance)`.
    // Additionally, a BankAccount must support an object initializer for
    // Owner — e.g. `new BankAccount(0) { Owner = "Eve" }` — which requires
    // a public setter on Owner.
    [Fact]
    public void Owner_SupportsObjectInitializer()
    {
        BankAccount account = new BankAccount(0) { Owner = "Eve" };

        Assert.Equal("Eve", account.Owner);
    }
}