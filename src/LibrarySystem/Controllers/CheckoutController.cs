using LibrarySystem.Application;
using LibrarySystem.Domain;
using LibrarySystem.Infrastructure;

namespace LibrarySystem.Controllers;

/// <summary>Borrow Item (UC02, SD 07.01). Run by the librarian handling the checkout (D1-01).</summary>
public class CheckoutController(
    Librarian librarian,
    IMemberRepository memberRepository,
    IPhysicalCopyRepository physicalCopyRepository,
    LoanFactory loanFactory,
    ReservationService reservationService)
{
    private CheckoutSession? _session;

    public CheckoutSession StartCheckoutSession()
    {
        _session = new CheckoutSession(librarian, loanFactory, reservationService);
        return _session;
    }

    /// <summary>Returns memberAccepted, eligibilityFailure(reason) or memberNotFound.</summary>
    public EligibilityResult IdentifyMember(string memberID)
    {
        CheckoutSession session = RequireSession();
        Member? member = memberRepository.FindById(memberID);
        if (member is null)
            return EligibilityResult.Ineligible($"Member {memberID} not found.");

        return session.SetMember(member);
    }

    public EligibilityResult IdentifyCopy(string copyID)
    {
        CheckoutSession session = RequireSession();
        PhysicalCopy? copy = physicalCopyRepository.FindById(copyID);
        if (copy is null)
            return EligibilityResult.Ineligible($"Copy {copyID} not found.");

        return session.AddCopy(copy);
    }

    public CheckoutResult ConfirmCheckout() => RequireSession().Confirm();

    private CheckoutSession RequireSession() =>
        _session ?? throw new InvalidOperationException("Call StartCheckoutSession first.");
}
