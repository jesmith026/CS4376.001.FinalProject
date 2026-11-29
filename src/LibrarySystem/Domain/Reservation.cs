using LibrarySystem.Enumerations;

namespace LibrarySystem.Domain;

/// <summary>
/// DCD: Reservation {createdAt, status}. Member "requests" 0..*; "reserved title" 1 LibraryTitle;
/// "holds" 1 -- 0..* Hold. Creator of Hold, because a Reservation records its Holds (SD 07.06).
/// </summary>
public class Reservation
{
    private static int _nextId;
    private readonly List<Hold> _holds = [];

    public Reservation(Member member, LibraryTitle title, DateTime createdAt)
    {
        ReservationID = $"RS{Interlocked.Increment(ref _nextId):D4}";
        Sequence = _nextId;
        Member = member;
        Title = title;
        CreatedAt = createdAt;
        Status = ReservationStatus.Active;
        member.RecordReservation(this);
    }

    public string ReservationID { get; }

    /// <summary>Tie-breaker for identical timestamps so first-come, first-served stays strict (D5-01).</summary>
    internal int Sequence { get; }

    public Member Member { get; }
    public LibraryTitle Title { get; }
    public DateTime CreatedAt { get; }
    public ReservationStatus Status { get; private set; }
    public IReadOnlyList<Hold> Holds => _holds;

    /// <summary>Active and not currently holding a copy, so still waiting in the queue.</summary>
    public bool IsAwaitingCopy => Status == ReservationStatus.Active && GetActiveHold() is null;

    public Hold AssignCopy(PhysicalCopy copy, DateTime expirationDate)
    {
        var hold = new Hold(this, copy, expirationDate);
        _holds.Add(hold);
        return hold;
    }

    public void Fulfill() => Status = ReservationStatus.Fulfilled;

    public Member GetMember() => Member;

    public Hold? GetActiveHold() => _holds.LastOrDefault(h => h.Status == HoldStatus.Active);
}
