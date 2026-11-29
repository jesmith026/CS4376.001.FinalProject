using LibrarySystem.Domain;

namespace LibrarySystem.Application;

/// <summary>DCD: CheckinFailure {reason}.</summary>
public sealed record CheckinFailure(PhysicalCopy Copy, string Reason);
