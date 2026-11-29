using LibrarySystem.Domain;
using LibrarySystem.Enumerations;

namespace LibrarySystem.Application;

/// <summary>
/// DCD: ProposedCheckin {condition, effectiveReturnDate}. One copy waiting in the return list
/// ("active loan" 1 Loan). The effective return date defaults to the identification date (UC03 step 7).
/// </summary>
public class ProposedCheckin(PhysicalCopy copy, Loan loan, DateTime identifiedOn)
{
    public PhysicalCopy Copy { get; } = copy;
    public Loan Loan { get; } = loan;
    public CopyCondition Condition { get; private set; } = CopyCondition.Good;
    public DateTime EffectiveReturnDate { get; private set; } = identifiedOn.Date;

    public void SetAssessment(CopyCondition condition, DateTime returnDate)
    {
        Condition = condition;
        EffectiveReturnDate = returnDate.Date;
    }

    public ReturnDetails GetReturnDetails() => new(Copy, Loan, Condition, EffectiveReturnDate);
}
