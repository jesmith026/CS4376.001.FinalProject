using LibrarySystem.Domain;

namespace LibrarySystem.Application;

/// <summary>Outcome of createReservation: the reservation (and any immediate hold), or a failure reason.</summary>
public sealed class ReservationResult
{
    private ReservationResult(Reservation? reservation, Hold? hold, string? failureReason)
    {
        Reservation = reservation;
        Hold = hold;
        FailureReason = failureReason;
    }

    public bool Succeeded => Reservation is not null;
    public Reservation? Reservation { get; }
    public Hold? Hold { get; }
    public string? FailureReason { get; }

    public static ReservationResult Success(Reservation reservation, Hold? hold) => new(reservation, hold, null);
    public static ReservationResult Failure(string reason) => new(null, null, reason);
}
