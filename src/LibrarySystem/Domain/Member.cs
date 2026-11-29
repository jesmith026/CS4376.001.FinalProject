using LibrarySystem.Enumerations;

namespace LibrarySystem.Domain;

/// <summary>
/// DCD: Member {ID, name, /membershipStatus}. Information Expert for its own
/// eligibility, because it knows its status, loans and charges.
/// </summary>
public class Member
{
    public const string ActiveStatus = "Active";
    public const string SuspendedStatus = "Suspended";

    private readonly List<Loan> _loans = [];               // "borrows"
    private readonly List<Reservation> _reservations = []; // "requests"
    private readonly List<Charge> _charges = [];           // "owes"

    public Member(string id, string name, string membershipStatus = ActiveStatus)
    {
        ID = id;
        Name = name;
        MembershipStatus = membershipStatus;
    }

    public string ID { get; }
    public string Name { get; }

    /// <summary>
    /// Derived in the DCD (from Suspensions). Suspensions are outside the implemented
    /// use cases, so the status is stored directly here.
    /// </summary>
    public string MembershipStatus { get; private set; }

    public IReadOnlyList<Loan> Loans => _loans;
    public IReadOnlyList<Reservation> Reservations => _reservations;
    public IReadOnlyList<Charge> Charges => _charges;

    public IEnumerable<Loan> ActiveLoans => _loans.Where(l => l.Status == LoanStatus.Active);

    public decimal OutstandingBalance => _charges.Where(c => !c.IsPaid).Sum(c => c.Amount);

    public bool IsActive => MembershipStatus == ActiveStatus;

    /// <summary>D3-01, D3-02, D6-02: active, under the loan limit, no overdue items, no unpaid charges.</summary>
    public EligibilityResult CheckBorrowingEligibility()
    {
        if (!IsActive)
            return EligibilityResult.Ineligible($"Membership is {MembershipStatus}; borrowing is not permitted.");

        int limit = LibraryPolicy.Current.MaxBorrowingLimit;
        if (ActiveLoans.Count() >= limit)
            return EligibilityResult.Ineligible($"Borrowing limit of {limit} active loans reached.");

        var overdue = ActiveLoans.Where(l => l.IsOverdue).Select(l => l.Copy.CopyID).ToList();
        if (overdue.Count > 0)
            return EligibilityResult.Ineligible($"Member has overdue items: {string.Join(", ", overdue)}.");

        if (OutstandingBalance > 0)
            return EligibilityResult.Ineligible($"Member has unpaid charges of ${OutstandingBalance:0.00}.");

        return EligibilityResult.Eligible;
    }

    public EligibilityResult CheckReservationEligibility() =>
        IsActive
            ? EligibilityResult.Eligible
            : EligibilityResult.Ineligible($"Membership is {MembershipStatus}; reservations are not permitted.");

    public EligibilityResult CheckHoldEligibility() =>
        IsActive
            ? EligibilityResult.Eligible
            : EligibilityResult.Ineligible($"Membership is {MembershipStatus}; a hold cannot be assigned.");

    internal void RecordLoan(Loan loan) => _loans.Add(loan);
    internal void RecordReservation(Reservation reservation) => _reservations.Add(reservation);
    internal void RecordCharge(Charge charge) => _charges.Add(charge);

    public override string ToString() => $"{ID} ({Name})";
}
