using LibrarySystem.Enumerations;

namespace LibrarySystem.Domain;

/// <summary>
/// DCD: Loan {checkoutDate, dueDate, returnDate, dailyFineRate, status, /isOverdue}.
/// Information Expert for completing itself and working out its overdue fine (SD 07.04).
/// Created only by LoanFactory (SD 07.02).
/// </summary>
public class Loan
{
    private static int _nextId;
    private readonly List<Charge> _charges = []; // "charges" 1 -- 0..* Charge

    /// <summary>
    /// SD 07.02: &lt;&lt;create&gt;&gt;(member, copy, librarian, dueDate, dailyFineRate),
    /// then the new loan sends markBorrowed() to the copy.
    /// </summary>
    public Loan(Member member, PhysicalCopy copy, Librarian librarian,
                DateTime checkoutDate, DateTime dueDate, decimal dailyFineRate)
    {
        LoanID = $"LN{Interlocked.Increment(ref _nextId):D4}";
        Member = member;
        Copy = copy;
        Librarian = librarian;
        CheckoutDate = checkoutDate.Date;
        DueDate = dueDate.Date;
        DailyFineRate = dailyFineRate;
        Status = LoanStatus.Active;

        member.RecordLoan(this);
        copy.RecordLoan(this);
        copy.MarkBorrowed();
    }

    public string LoanID { get; }
    public Member Member { get; }
    public PhysicalCopy Copy { get; }
    public Librarian Librarian { get; }   // "processes"
    public DateTime CheckoutDate { get; }
    public DateTime DueDate { get; }
    public DateTime? ReturnDate { get; private set; }
    public decimal DailyFineRate { get; }
    public LoanStatus Status { get; private set; }
    public IReadOnlyList<Charge> Charges => _charges;

    /// <summary>Derived "/isOverdue". Fines start the day after the due date (D4-01).</summary>
    public bool IsOverdue => DaysOverdue > 0;

    public int DaysOverdue
    {
        get
        {
            var end = ReturnDate ?? LibraryClock.Current.Today;
            return Math.Max(0, (end.Date - DueDate).Days);
        }
    }

    /// <summary>SD 07.04 "Complete Loan". The DCD calls this completeReturn(returnDate).</summary>
    public Loan CompleteLoan(DateTime returnDate)
    {
        RecordReturnDate(returnDate);

        decimal overdueAmount = CalculateOverdueAmount();
        if (overdueAmount > 0)
        {
            FineRules fineRules = LibraryPolicy.Current.GetFineRules();
            decimal chargeAmount = ApplyFineCap(overdueAmount, fineRules);
            if (chargeAmount > 0)
            {
                _ = new Charge(this, chargeAmount,
                    $"Late fine: {DaysOverdue} day(s) x ${DailyFineRate:0.00}");
            }
        }

        CloseLoan();
        Copy.ReleaseBorrowedCopy();
        return this;
    }

    public decimal CalculateOverdueAmount() => DaysOverdue * DailyFineRate;

    public void CloseLoan() => Status = LoanStatus.Closed;

    private void RecordReturnDate(DateTime returnDate) => ReturnDate = returnDate.Date;

    /// <summary>D4-01: the fine never exceeds the replacement cost (or the policy maximum).</summary>
    private decimal ApplyFineCap(decimal amount, FineRules fineRules) =>
        Math.Min(amount, Math.Min(fineRules.MaxFineAmount, Copy.ReplacementCost));

    internal void RecordCharge(Charge charge) => _charges.Add(charge);
}
