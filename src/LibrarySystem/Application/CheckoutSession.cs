using LibrarySystem.Domain;
using LibrarySystem.Enumerations;

namespace LibrarySystem.Application;

/// <summary>
/// DCD: CheckoutSession. Holds the state of one Borrow Item session (selected member,
/// proposed copies) and coordinates SD 07.01. Created by CheckoutController (Creator).
/// </summary>
public class CheckoutSession(Librarian librarian, LoanFactory loanFactory, ReservationService reservationService)
{
    private readonly List<PhysicalCopy> _proposedCopies = []; // "proposed copies" 0..*

    public Librarian Librarian { get; } = librarian;
    public Member? Member { get; private set; }               // "selected member" 1
    public IReadOnlyList<PhysicalCopy> ProposedCopies => _proposedCopies;

    public EligibilityResult SetMember(Member member)
    {
        EligibilityResult eligibilityResult = member.CheckBorrowingEligibility();
        if (eligibilityResult.IsEligible)
            Member = member;
        return eligibilityResult;
    }

    /// <summary>Returns Eligible ("copyAdded") or a rejection reason.</summary>
    public EligibilityResult AddCopy(PhysicalCopy copy)
    {
        if (Member is null)
            return EligibilityResult.Ineligible("No eligible member has been identified for this checkout.");
        if (_proposedCopies.Contains(copy))
            return EligibilityResult.Ineligible($"Copy {copy.CopyID} is already in this checkout.");

        bool availabilityResult = copy.CanCheckoutTo(Member);
        if (!availabilityResult)
            return EligibilityResult.Ineligible(DescribeRejection(copy, Member));

        AddToCheckout(copy);
        return EligibilityResult.Eligible;
    }

    /// <summary>
    /// Re-checks every proposed copy at confirmation, then creates the loans. A rejected copy
    /// changes nothing (D8-01).
    /// </summary>
    public CheckoutResult Confirm()
    {
        if (Member is null)
            throw new InvalidOperationException("Cannot confirm a checkout without a member.");

        var result = new CheckoutResult();
        DateTime today = LibraryClock.Current.Today;

        foreach (PhysicalCopy copy in _proposedCopies)
        {
            EligibilityResult eligibilityResult = Member.CheckBorrowingEligibility();
            bool availabilityResult = copy.CanCheckoutTo(Member);

            if (eligibilityResult.IsEligible && availabilityResult)
            {
                bool heldForMember = copy.AvailabilityStatus == CopyAvailability.OnHold;

                Loan loan = loanFactory.CreateLoan(Member, copy, Librarian, today);

                if (heldForMember)
                    reservationService.FulfillReservation(Member, copy);

                result.AddSuccess(loan);
            }
            else
            {
                string reason = !eligibilityResult.IsEligible
                    ? eligibilityResult.Reason!
                    : DescribeRejection(copy, Member);
                result.AddFailure(copy, reason);
            }
        }

        return result;
    }

    private void AddToCheckout(PhysicalCopy copy) => _proposedCopies.Add(copy);

    private static string DescribeRejection(PhysicalCopy copy, Member member)
    {
        if (!copy.IsInCirculation)
            return $"Copy {copy.CopyID} is {copy.AdministrativeStatus} and not in circulation.";

        return copy.AvailabilityStatus switch
        {
            CopyAvailability.Borrowed => $"Copy {copy.CopyID} is already checked out.",
            CopyAvailability.OnHold when copy.GetActiveHold()?.Reservation.GetMember() == member =>
                $"The hold on copy {copy.CopyID} has expired.",
            CopyAvailability.OnHold => $"Copy {copy.CopyID} is on hold for another member.",
            _ => $"Copy {copy.CopyID} is not available.",
        };
    }
}
