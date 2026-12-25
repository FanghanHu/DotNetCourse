// ============================================================================
// Chapter 2, Course 3 Quiz — Interfaces and Abstract Classes
// ============================================================================
// Your job: complete the contracts and templates in `Notifications.cs` so
// that the tests below pass. Run `dotnet test` after each change.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `Notifications.cs`.
// ============================================================================

namespace Quiz;

public class NotificationTests
{
    // ----------------------------------------------------------------------------
    // Test 1: Interface implementation
    // ----------------------------------------------------------------------------
    // EmailNotifier and SmsNotifier implement INotifier. Send("Ann") must
    // return "Email to Ann" and "SMS to Ann" respectively.
    [Fact]
    public void Notifiers_ImplementInterface()
    {
        INotifier email = new EmailNotifier();
        INotifier sms = new SmsNotifier();

        Assert.Equal("Email to Ann", email.Send("Ann"));
        Assert.Equal("SMS to Ann", sms.Send("Ann"));
    }

    // ----------------------------------------------------------------------------
    // Test 2: Polymorphism through the interface
    // ----------------------------------------------------------------------------
    // NotifyAll must send through every notifier in the list and return the
    // combined messages joined with "; ".
    [Fact]
    public void NotifyAll_SendsThroughEveryNotifier()
    {
        List<INotifier> notifiers = new()
        {
            new EmailNotifier(),
            new SmsNotifier()
        };

        Assert.Equal("Email to Jo; SMS to Jo", NotifyAll(notifiers, "Jo"));
    }
    // LogNotifier inherits from NotifierBase, which provides Format() that
    // returns "LOG[{message}]". LogNotifier("hi").Format() → "LOG[hi]".
    [Fact]
    public void AbstractBase_ProvidesSharedBehavior()
    {
        LogNotifier log = new LogNotifier();

        Assert.Equal("LOG[hi]", log.Format("hi"));
    }

    // ----------------------------------------------------------------------------
    // Test 4: Abstract member must be overridden
    // ----------------------------------------------------------------------------
    // NotifierBase declares `abstract string Deliver(string message)`.
    // LogNotifier overrides it to return "Logged: {message}".
    [Fact]
    public void AbstractMember_IsOverriddenBySubclass()
    {
        LogNotifier log = new LogNotifier();

        Assert.Equal("Logged: hello", log.Deliver("hello"));
    }

    // ----------------------------------------------------------------------------
    // Test 5: Interface + abstract class together
    // ----------------------------------------------------------------------------
    // EmailNotifier extends NotifierBase AND implements INotifier.
    // Its Send(message) must return the result of Deliver(message) —
    // i.e. the abstract implementation flowing through the interface.
    // Deliver returns "Email to {message}".
    [Fact]
    public void EmailNotifier_CombinesBaseAndInterface()
    {
        INotifier notifier = new EmailNotifier();

        Assert.Equal("Email to urgent", notifier.Send("urgent"));
    }

    // ----------------------------------------------------------------------------
    // Test 6: A new implementation of the same interface
    // ----------------------------------------------------------------------------
    // Write (in Notifications.cs) a PushNotifier that implements INotifier
    // and returns "Push to {message}" from Send. Prove it works through
    // the interface contract.
    [Fact]
    public void PushNotifier_FollowsTheContract()
    {
        INotifier push = new PushNotifier();

        Assert.Equal("Push to fire!", push.Send("fire!"));
    }

    // ----------------------------------------------------------------------------
    // Helper used by Test 2 — given, don't modify.
    // ----------------------------------------------------------------------------
    private static string NotifyAll(List<INotifier> notifiers, string message)
    {
        List<string> results = new();
        foreach (INotifier notifier in notifiers)
        {
            results.Add(notifier.Send(message));
        }
        return string.Join("; ", results);
    }
}