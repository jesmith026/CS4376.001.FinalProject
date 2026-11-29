namespace LibrarySystem.Domain;

/// <summary>
/// Return type of Member.checkBorrowingEligibility / checkReservationEligibility /
/// checkHoldEligibility in the DCD. Carries the reason for a refusal (D8-02).
/// </summary>
public sealed class EligibilityResult
{
    private EligibilityResult(bool isEligible, string? reason)
    {
        IsEligible = isEligible;
        Reason = reason;
    }

    public bool IsEligible { get; }
    public string? Reason { get; }

    public static EligibilityResult Eligible { get; } = new(true, null);

    public static EligibilityResult Ineligible(string reason) => new(false, reason);

    public override string ToString() => IsEligible ? "Eligible" : $"Ineligible: {Reason}";
}
