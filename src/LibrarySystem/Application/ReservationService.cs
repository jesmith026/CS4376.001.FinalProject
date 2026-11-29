using LibrarySystem.Domain;
using LibrarySystem.Infrastructure;

namespace LibrarySystem.Application;

/// <summary>
/// DCD: ReservationService. Owns the reservation queue rules (D5-01, D5-02) so that
/// checkout, check-in and reserve all use the same logic (High Cohesion, Low Coupling).
/// </summary>
public class ReservationService(
    IReservationRepository reservationRepository,
    IPhysicalCopyRepository physicalCopyRepository,
    NotificationService notificationService)
{
    /// <summary>SD 07.05 Reserve Item, from createReservation(member, title) onward.</summary>
    public ReservationResult CreateReservation(Member member, LibraryTitle title)
    {
        EligibilityResult eligibility = member.CheckReservationEligibility();
        if (!eligibility.IsEligible)
            return ReservationResult.Failure(eligibility.Reason!);

        var reservation = new Reservation(member, title, LibraryClock.Current.Now);
        AddToReservationQueue(reservation);

        IReadOnlyList<PhysicalCopy> candidateCopies = physicalCopyRepository.FindCopiesForTitle(title);
        PhysicalCopy? assignable = null;
        foreach (PhysicalCopy candidateCopy in candidateCopies)
        {
            if (candidateCopy.IsAvailable())
            {
                assignable = candidateCopy;
                break;
            }
        }

        Hold? hold = assignable is not null ? AssignHold(title, assignable) : null;
        return ReservationResult.Success(reservation, hold);
    }

    /// <summary>
    /// SD 07.06 "Assign Hold". Walks the queue in priority order and gives the copy to the first
    /// eligible member. Ineligible members keep their place in the queue.
    /// </summary>
    public Hold? AssignHold(LibraryTitle title, PhysicalCopy copy)
    {
        foreach (Reservation reservation in SelectReservationByPriority(title))
        {
            Member member = reservation.GetMember();
            EligibilityResult eligibility = member.CheckHoldEligibility();
            if (!eligibility.IsEligible)
                continue; // preserve reservation priority and continue to next reservation

            DateTime expirationDate = LibraryClock.Current.Today.AddDays(LibraryPolicy.Current.HoldDurationDays);
            Hold hold = reservation.AssignCopy(copy, expirationDate);
            copy.MarkOnHold();
            notificationService.NotifyHoldAvailable(member, hold);
            return hold; // stop evaluating queue
        }

        return null;
    }

    /// <summary>
    /// SD 07.03 processReturnedCopy(copy). Called after the loan released the copy. Hands the copy
    /// to the next reservation if there is one; otherwise it stays Available. Returns the hold, if any.
    /// </summary>
    public Hold? ProcessReturnedCopy(PhysicalCopy copy)
    {
        if (!copy.IsAvailable())
            return null; // e.g. removed from circulation after being damaged beyond repair

        return AssignHold(copy.Title, copy);
    }

    /// <summary>SD 07.01 fulfillReservation(member, copy): the held copy was checked out by its reserver.</summary>
    public void FulfillReservation(Member member, PhysicalCopy copy)
    {
        Hold? hold = copy.GetActiveHold();
        if (hold is null || hold.Reservation.GetMember() != member)
            return;

        hold.Fulfill();
        hold.Reservation.Fulfill();
    }

    private void AddToReservationQueue(Reservation reservation) => reservationRepository.Save(reservation);

    /// <summary>First-come, first-served by creation time (D5-01).</summary>
    private IEnumerable<Reservation> SelectReservationByPriority(LibraryTitle title) =>
        reservationRepository.FindAllForTitle(title)
            .Where(r => r.IsAwaitingCopy)
            .OrderBy(r => r.CreatedAt)
            .ThenBy(r => r.Sequence);
}
