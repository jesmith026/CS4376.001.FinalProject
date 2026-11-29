using LibrarySystem.Domain;

namespace LibrarySystem.Application;

/// <summary>DCD: CheckoutFailure {reason}.</summary>
public sealed record CheckoutFailure(PhysicalCopy Copy, string Reason);
