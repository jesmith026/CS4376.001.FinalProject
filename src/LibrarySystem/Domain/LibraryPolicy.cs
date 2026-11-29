using LibrarySystem.Enumerations;

namespace LibrarySystem.Domain;

/// <summary>
/// DCD: LibraryPolicy {maxFineAmount, maxBorrowingLimit}. Holds the configurable rules
/// (D3-02, D3-03, D4-01, D5-02) so they can change without code changes.
/// There is a single policy for the library; <see cref="Current"/> is the Singleton accessor.
/// </summary>
public class LibraryPolicy
{
    private readonly Dictionary<ResourceType, int> _loanPeriodDays = new()
    {
        [ResourceType.Book] = 21,
        [ResourceType.Audiobook] = 14,
        [ResourceType.DVD] = 7,
    };

    private readonly Dictionary<ResourceType, decimal> _dailyFineRates = new()
    {
        [ResourceType.Book] = 0.25m,
        [ResourceType.Audiobook] = 0.10m,
        [ResourceType.DVD] = 0.50m,
    };

    public static LibraryPolicy Current { get; set; } = new();

    /// <summary>Library-wide ceiling on a single overdue fine. The replacement cost cap (D4-01) also applies.</summary>
    public decimal MaxFineAmount { get; set; } = 100.00m;

    public int MaxBorrowingLimit { get; set; } = 5;

    public int HoldDurationDays { get; set; } = 3;

    public DateTime CalculateDueDate(ResourceType resourceType, DateTime date) =>
        date.Date.AddDays(_loanPeriodDays[resourceType]);

    public decimal GetDailyFineRate(ResourceType resourceType) => _dailyFineRates[resourceType];

    /// <summary>SD 07.04 getFineRules().</summary>
    public FineRules GetFineRules() => new(MaxFineAmount);

    public int GetLoanPeriodDays(ResourceType resourceType) => _loanPeriodDays[resourceType];

    public void SetLoanPeriod(ResourceType resourceType, int days) => _loanPeriodDays[resourceType] = days;

    public void SetDailyFineRate(ResourceType resourceType, decimal rate) => _dailyFineRates[resourceType] = rate;
}
