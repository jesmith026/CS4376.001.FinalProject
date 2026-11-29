using LibrarySystem.Domain;

namespace LibrarySystem.Application;

/// <summary>
/// DCD: NotificationService.notifyHoldAvailable(member, hold). Email sending (D6-05) is out of
/// scope, so the message goes to a sink (the console in the CLI) and is kept for tests.
/// </summary>
public class NotificationService(Action<string>? sink = null)
{
    private readonly List<string> _sent = [];

    public IReadOnlyList<string> Sent => _sent;

    public void NotifyHoldAvailable(Member member, Hold hold)
    {
        string message =
            $"To {member.Name} ({member.ID}): \"{hold.Copy.Title.Name}\" (copy {hold.Copy.CopyID}) " +
            $"is on hold for you until {hold.ExpirationDate:yyyy-MM-dd}.";
        _sent.Add(message);
        sink?.Invoke(message);
    }
}
