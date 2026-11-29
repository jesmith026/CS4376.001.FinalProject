using LibrarySystem.Enumerations;

namespace LibrarySystem.Domain;

/// <summary>
/// DCD: PhysicalCopy {copyID, administrativeStatus, availabilityStatus, replacementCost}.
/// Information Expert for its own circulation state: whether it can be checked out,
/// its active loan, and its active hold.
/// </summary>
public class PhysicalCopy
{
    private readonly List<Loan> _loanHistory = [];   // "loan history" 1 -- 0..* Loan
    private readonly List<Hold> _holds = [];         // "assigned copy" 1 -- 0..* Hold

    public PhysicalCopy(string copyID, LibraryTitle title, decimal replacementCost)
    {
        CopyID = copyID;
        Title = title;
        ReplacementCost = replacementCost;
        AdministrativeStatus = CopyAdminStatus.Active;
        AvailabilityStatus = CopyAvailability.Available;
        Condition = CopyCondition.Good;
        title.AddCopy(this);
    }

    public string CopyID { get; }
    public LibraryTitle Title { get; }
    public CopyAdminStatus AdministrativeStatus { get; private set; }
    public CopyAvailability AvailabilityStatus { get; private set; }
    public decimal ReplacementCost { get; }
    public CopyCondition Condition { get; private set; }

    public IReadOnlyList<Loan> LoanHistory => _loanHistory;
    public IReadOnlyList<Hold> Holds => _holds;

    public bool IsInCirculation => AdministrativeStatus == CopyAdminStatus.Active;

    public Loan? GetActiveLoan() => _loanHistory.LastOrDefault(l => l.Status == LoanStatus.Active);

    /// <summary>Not in the DCD; helper used by canCheckoutTo and fulfillReservation.</summary>
    public Hold? GetActiveHold() => _holds.LastOrDefault(h => h.Status == HoldStatus.Active);

    /// <summary>
    /// True when the copy is in circulation and either Available, or OnHold for
    /// this member with an unexpired hold (D5-02: others cannot borrow a held copy).
    /// </summary>
    public bool CanCheckoutTo(Member member)
    {
        if (!IsInCirculation) return false;

        return AvailabilityStatus switch
        {
            CopyAvailability.Available => true,
            CopyAvailability.OnHold => GetActiveHold() is { } hold
                                       && hold.Reservation.GetMember() == member
                                       && !hold.IsExpired(LibraryClock.Current.Today),
            _ => false,
        };
    }

    public bool IsAvailable() => IsInCirculation && AvailabilityStatus == CopyAvailability.Available;

    public void MarkBorrowed() => AvailabilityStatus = CopyAvailability.Borrowed;

    public void ReleaseBorrowedCopy() =>
        AvailabilityStatus = IsInCirculation ? CopyAvailability.Available : CopyAvailability.Unavailable;

    public void MarkOnHold() => AvailabilityStatus = CopyAvailability.OnHold;

    /// <summary>A copy damaged beyond repair leaves circulation permanently (D7-03).</summary>
    public void UpdateCondition(CopyCondition condition)
    {
        Condition = condition;
        if (condition == CopyCondition.DamagedBeyondRepair)
        {
            AdministrativeStatus = CopyAdminStatus.Removed;
            AvailabilityStatus = CopyAvailability.Unavailable;
        }
    }

    internal void RecordLoan(Loan loan) => _loanHistory.Add(loan);

    internal void RecordHold(Hold hold) => _holds.Add(hold);

    public override string ToString() => $"{CopyID} ({Title.Name})";
}
