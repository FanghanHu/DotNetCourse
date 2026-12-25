// ============================================================================
// Chapter 3, Course 4 Quiz — Exception Handling
// ============================================================================
// Your job: implement the exception-handling code in `Errors.cs` so that
// the tests below pass. Run `dotnet test` after each change.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `Errors.cs`.
// ============================================================================

namespace Quiz;

public class ErrorsTests
{
    // ----------------------------------------------------------------------------
    // Test 1: A custom exception type
    // ----------------------------------------------------------------------------
    // InsufficientFundsException must derive from Exception and carry two
    // pieces of typed data: Balance (decimal) and Requested (decimal).
    [Fact]
    public void InsufficientFunds_CarriesTypedData()
    {
        InsufficientFundsException ex = new InsufficientFundsException(10m, 50m);

        Assert.Equal(10m, ex.Balance);
        Assert.Equal(50m, ex.Requested);
        Assert.Contains("10", ex.Message);   // message mentions the balance
        Assert.IsAssignableFrom<Exception>(ex);
    }

    // ----------------------------------------------------------------------------
    // Test 2: Throwing from a method
    // ----------------------------------------------------------------------------
    // Withdraw(balance, amount) must throw InsufficientFundsException when
    // amount > balance, and return the new balance otherwise.
    [Fact]
    public void Withdraw_ThrowsWhenInsufficient()
    {
        // Happy path:
        Assert.Equal(40m, Errors.Withdraw(100m, 60m));

        // Error path:
        InsufficientFundsException ex = Assert.Throws<InsufficientFundsException>(
            () => Errors.Withdraw(10m, 50m));
        Assert.Equal(10m, ex.Balance);
    }

    // ----------------------------------------------------------------------------
    // Test 3: try/catch with a specific type
    // ----------------------------------------------------------------------------
    // ParseSafely(text) must return the parsed int, or null when the text
    // is not a valid integer — catching FormatException (or using
    // int.TryParse, which is the idiomatic C# way; the test only checks
    // behavior).
    [Fact]
    public void ParseSafely_ReturnsNullForInvalidInput()
    {
        Assert.Equal(42, Errors.ParseSafely("42"));
        Assert.Null(Errors.ParseSafely("abc"));
        Assert.Null(Errors.ParseSafely(""));
    }

    // ----------------------------------------------------------------------------
    // Test 4: finally always runs
    // ----------------------------------------------------------------------------
    // WithFinally(action) must run `action`, then ALWAYS append "finally"
    // to the returned log — whether action threw or not. The test passes
    // an action that throws and checks the log still contains "finally".
    [Fact]
    public void WithFinally_RunsFinallyEvenOnThrow()
    {
        string log = Errors.WithFinally(() =>
        {
            throw new InvalidOperationException("boom");
        });

        Assert.Contains("finally", log);
    }

    // ----------------------------------------------------------------------------
    // Test 5: Exception filters (`when`)
    // ----------------------------------------------------------------------------
    // Classify(Exception ex) must return:
    //   - "not-found" for an HttpRequestException with StatusCode 404
    //   - "server-error" for HttpRequestException with StatusCode >= 500
    //   - "other" for anything else
    // Use `catch (HttpRequestException ex) when (...)` filters.
    [Fact]
    public void Classify_UsesExceptionFilters()
    {
        Assert.Equal("not-found", Errors.Classify(new HttpRequestException(404)));
        Assert.Equal("server-error", Errors.Classify(new HttpRequestException(503)));
        Assert.Equal("other", Errors.Classify(new InvalidOperationException("x")));
    }

    // ----------------------------------------------------------------------------
    // Test 6: Re-throwing preserves the exception
    // ----------------------------------------------------------------------------
    // RethrowSame(Exception ex) must re-throw the SAME exception object
    // (bare `throw;`, not `throw ex;`). The test checks that the caught
    // exception is reference-equal to the one thrown.
    [Fact]
    public void RethrowSame_PreservesExceptionIdentity()
    {
        InvalidOperationException original = new("original");

        InvalidOperationException caught = Assert.Throws<InvalidOperationException>(
            () => Errors.RethrowSame(original));

        Assert.Same(original, caught);
    }
}

// ----------------------------------------------------------------------------
// Supporting types used by the tests — given.
// ----------------------------------------------------------------------------
public class HttpRequestException : Exception
{
    public int StatusCode { get; }

    public HttpRequestException(int statusCode)
        : base($"HTTP {statusCode}")
    {
        StatusCode = statusCode;
    }
}