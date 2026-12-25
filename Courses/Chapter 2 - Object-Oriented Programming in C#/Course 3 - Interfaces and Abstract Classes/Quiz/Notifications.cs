// ============================================================================
// YOUR TASK: complete the notification contracts and templates below.
// ============================================================================
// The interface INotifier and abstract class NotifierBase are given.
// Your job: implement the notifiers that use them, following the TODOs.
// Read `NotificationTests.cs` for the exact expected behavior.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

// ----------------------------------------------------------------------------
// The interface — given. Every notifier must be able to Send a message.
// ----------------------------------------------------------------------------
public interface INotifier
{
    string Send(string message);
}

// ----------------------------------------------------------------------------
// The abstract base class — given. It provides shared behavior (Format)
// and forces subclasses to implement Deliver.
// ----------------------------------------------------------------------------
public abstract class NotifierBase
{
    // Concrete member: shared by every subclass, free of charge.
    public string Format(string message)
    {
        return $"LOG[{message}]";
    }

    // Abstract member: NO body. Every concrete subclass MUST provide one.
    public abstract string Deliver(string message);
}

// ----------------------------------------------------------------------------
// TODO #1: Complete `EmailNotifier`, which extends NotifierBase AND
//   implements INotifier.
//   - Deliver(message) must return "Email to {message}".
//   - Send(message) must return the result of Deliver(message).
// ----------------------------------------------------------------------------
public class EmailNotifier : NotifierBase, INotifier
{
    public string Send(string message)
    {
        throw new NotImplementedException();
    }

    public override string Deliver(string message)
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #2: Complete `SmsNotifier`, which implements INotifier.
//   Send(message) must return "SMS to {message}".
//   (It does NOT need to extend NotifierBase.)
// ----------------------------------------------------------------------------
public class SmsNotifier : INotifier
{
    public string Send(string message)
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #3: Complete `LogNotifier`, which extends NotifierBase.
//   Its Deliver(message) must return "Logged: {message}".
//   (Format comes for free from the base class — don't rewrite it.)
// ----------------------------------------------------------------------------
public class LogNotifier : NotifierBase
{
    public override string Deliver(string message)
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #4: Complete `PushNotifier`, which implements INotifier.
//   Send(message) must return "Push to {message}".
// ----------------------------------------------------------------------------
public class PushNotifier : INotifier
{
    public string Send(string message)
    {
        throw new NotImplementedException();
    }
}