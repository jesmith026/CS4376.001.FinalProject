namespace LibrarySystem.Domain;

/// <summary>
/// Source of "now" for the domain. Not in the DCD: it exists so that due dates,
/// overdue fines and hold expiry can be demonstrated by moving a simulated date.
/// </summary>
public interface IClock
{
    DateTime Now { get; }
    DateTime Today { get; }
}
