using LibrarySystem.Domain;
using LibrarySystem.Enumerations;

namespace LibrarySystem.Application;

/// <summary>
/// DCD: CheckinSession. Holds the state of one Return Item session and coordinates SD 07.03.
/// Created by CheckinController (Creator).
/// </summary>
public class CheckinSession(ReservationService reservationService)
{
    private readonly List<ProposedCheckin> _proposedReturns = []; // "proposed returns" 0..*

    public IReadOnlyList<ProposedCheckin> ProposedReturns => _proposedReturns;

    /// <summary>Returns Eligible ("copyIdentified") or an identification failure.</summary>
    public EligibilityResult AddCopy(PhysicalCopy copy)
    {
        if (_proposedReturns.Any(p => p.Copy == copy))
            return EligibilityResult.Ineligible($"Copy {copy.CopyID} is already in this return session.");

        Loan? loan = copy.GetActiveLoan();
        if (loan is null)
            return EligibilityResult.Ineligible($"Copy {copy.CopyID} has no active loan.");

        _proposedReturns.Add(new ProposedCheckin(copy, loan, LibraryClock.Current.Today));
        return EligibilityResult.Eligible;
    }

    /// <summary>SD 07.03 setReturnDetails(copyID, condition, returnDate). The DCD calls it setReturnDetail.</summary>
    public bool SetReturnDetails(string copyID, CopyCondition condition, DateTime? returnDate)
    {
        ProposedCheckin? proposed = Find(copyID);
        if (proposed is null) return false;

        proposed.SetAssessment(condition, returnDate ?? proposed.EffectiveReturnDate);
        return true;
    }

    public CheckinResult Confirm()
    {
        var result = new CheckinResult();

        foreach (ProposedCheckin proposed in _proposedReturns)
        {
            ReturnDetails details = proposed.GetReturnDetails();
            string? invalidReason = ValidateReturn(details);

            if (invalidReason is null)
            {
                Loan completedLoan = details.Loan.CompleteLoan(details.ReturnDate);   // ref: Complete Loan
                details.Copy.UpdateCondition(details.Condition);
                reservationService.ProcessReturnedCopy(details.Copy);
                result.AddSuccess(completedLoan);
            }
            else
            {
                result.AddFailure(details.Copy, invalidReason);
            }
        }

        return result;
    }

    public ProposedCheckin? Find(string copyID) =>
        _proposedReturns.FirstOrDefault(p => string.Equals(p.Copy.CopyID, copyID, StringComparison.OrdinalIgnoreCase));

    private static string? ValidateReturn(ReturnDetails details)
    {
        if (details.Loan.Status != LoanStatus.Active)
            return $"Loan {details.Loan.LoanID} for copy {details.Copy.CopyID} is no longer active.";
        if (details.ReturnDate < details.Loan.CheckoutDate)
            return $"Return date {details.ReturnDate:yyyy-MM-dd} is before the checkout date {details.Loan.CheckoutDate:yyyy-MM-dd}.";
        if (details.ReturnDate > LibraryClock.Current.Today)
            return $"Return date {details.ReturnDate:yyyy-MM-dd} is in the future.";
        return null;
    }
}
