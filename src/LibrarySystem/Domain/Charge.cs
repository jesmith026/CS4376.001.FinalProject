namespace LibrarySystem.Domain;

/// <summary>DCD: Charge {amount, reason, /isPaid}. Loan 1 -- 0..* Charge; Member "owes".</summary>
public class Charge
{
    private static int _nextId;

    public Charge(Loan loan, decimal amount, string reason)
    {
        ChargeID = $"CH{Interlocked.Increment(ref _nextId):D4}";
        Loan = loan;
        Amount = amount;
        Reason = reason;
        loan.RecordCharge(this);
        loan.Member.RecordCharge(this);
    }

    public string ChargeID { get; }
    public Loan Loan { get; }
    public decimal Amount { get; }
    public string Reason { get; }

    /// <summary>Derived from Payments in the DCD. Payments (UC09) are not implemented, so this stays false.</summary>
    public bool IsPaid => false;
}
