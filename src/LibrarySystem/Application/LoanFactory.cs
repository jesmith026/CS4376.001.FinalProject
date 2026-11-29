using LibrarySystem.Domain;

namespace LibrarySystem.Application;

/// <summary>
/// DCD: LoanFactory.createLoan(member, copy, librarian, date). Realizes SD 07.02 "Create Loan".
/// Creating a Loan needs policy lookups (due date, fine rate), so a factory (Pure Fabrication)
/// keeps that work out of CheckoutSession (High Cohesion).
/// </summary>
public class LoanFactory
{
    public Loan CreateLoan(Member member, PhysicalCopy copy, Librarian librarian, DateTime date)
    {
        LibraryPolicy policy = LibraryPolicy.Current;
        DateTime dueDate = policy.CalculateDueDate(copy.Title.ResourceType, date);
        decimal dailyFineRate = policy.GetDailyFineRate(copy.Title.ResourceType);
        return new Loan(member, copy, librarian, date, dueDate, dailyFineRate);
    }
}
