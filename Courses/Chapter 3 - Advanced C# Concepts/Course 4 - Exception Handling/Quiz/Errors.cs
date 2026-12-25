// ============================================================================
// YOUR TASK: implement the exception-handling code below.
// ============================================================================
// Read `ErrorsTests.cs` for the exact expected behavior. Each TODO tells
// you what to write.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

// ----------------------------------------------------------------------------
// TODO #1: Complete the custom exception `InsufficientFundsException`:
//   - derive from Exception
//   - carry typed data: Balance (decimal) and Requested (decimal)
//   - its Message must mention the balance (the test checks for "10")
//   - constructor: InsufficientFundsException(decimal balance, decimal requested)
// ----------------------------------------------------------------------------
public class InsufficientFundsException : Exception
{
    public decimal Balance { get; }
    public decimal Requested { get; }

    public InsufficientFundsException(decimal balance, decimal requested)
        : base("...")   // TODO: build a message that includes the balance
    {
        // TODO: assign Balance and Requested.
        throw new NotImplementedException();
    }
}

public static class Errors
{
    // TODO #2: Implement Withdraw(balance, amount):
    //   - if amount > balance, throw InsufficientFundsException(balance, amount)
    //   - otherwise return balance - amount
    public static decimal Withdraw(decimal balance, decimal amount)
    {
        throw new NotImplementedException();
    }

    // TODO #3: Implement ParseSafely(text):
    //   - return the parsed int when text is a valid integer
    //   - return null when it is not (catch the exception, or use
    //     int.TryParse — both are acceptable; the test checks behavior)
    public static int? ParseSafely(string text)
    {
        throw new NotImplementedException();
    }

    // TODO #4: Implement WithFinally(action):
    //   - run `action` inside a try block
    //   - catch any exception (the test's action throws)
    //   - in a finally block, append "finally" to a log string
    //   - return the log (it must always contain "finally")
    public static string WithFinally(Action action)
    {
        throw new NotImplementedException();
    }

    // TODO #5: Implement Classify(ex):
    //   - "not-found" for HttpRequestException with StatusCode 404
    //   - "server-error" for HttpRequestException with StatusCode >= 500
    //   - "other" for anything else
    //   Use exception filters: `catch (HttpRequestException ex) when (...)`
    //   (or a switch expression with `when` guards — both work).
    public static string Classify(Exception ex)
    {
        throw new NotImplementedException();
    }

    // TODO #6: Implement RethrowSame(ex):
    //   - catch `ex` and re-throw it with a BARE `throw;`
    //     (NOT `throw ex;` — that resets the stack trace and, more
    //     importantly for this test, the test checks object identity)
    public static void RethrowSame(Exception ex)
    {
        throw new NotImplementedException();
    }
}