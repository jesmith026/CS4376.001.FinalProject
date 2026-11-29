using LibrarySystem.Application;
using LibrarySystem.Domain;
using LibrarySystem.Enumerations;
using LibrarySystem.Infrastructure;

namespace LibrarySystem.Controllers;

/// <summary>Return Item (UC03, SD 07.03).</summary>
public class CheckinController(
    IPhysicalCopyRepository physicalCopyRepository,
    ReservationService reservationService)
{
    private CheckinSession? _session; // "manages" 1 -- 0..* CheckinSession

    public CheckinSession StartCheckinSession()
    {
        _session = new CheckinSession(reservationService);
        return _session;
    }

    /// <summary>Returns copyIdentified or an identification failure (copy not found / no active loan).</summary>
    public EligibilityResult IdentifyCopy(string copyID)
    {
        CheckinSession session = RequireSession();
        PhysicalCopy? copy = physicalCopyRepository.FindById(copyID);
        if (copy is null)
            return EligibilityResult.Ineligible($"Copy {copyID} not found."); // record identification failure

        return session.AddCopy(copy);
    }

    /// <summary>Returns true (assessmentAccepted) when the copy is in the session.</summary>
    public bool AssessReturn(string copyID, CopyCondition condition, DateTime? returnDate = null) =>
        RequireSession().SetReturnDetails(copyID, condition, returnDate);

    /// <summary>SD 07.03 confirmReturns(). The DCD calls it confirmReturn().</summary>
    public CheckinResult ConfirmReturns() => RequireSession().Confirm();

    private CheckinSession RequireSession() =>
        _session ?? throw new InvalidOperationException("Call StartCheckinSession first.");
}
