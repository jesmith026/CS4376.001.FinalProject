using LibrarySystem.Domain;

namespace LibrarySystem.Infrastructure;

public sealed class InMemoryReservationRepository : IReservationRepository
{
    private readonly List<Reservation> _reservations = [];

    public void Save(Reservation reservation)
    {
        if (!_reservations.Contains(reservation)) _reservations.Add(reservation);
    }

    public IReadOnlyList<Reservation> FindAllForMember(string memberID) =>
        [.. _reservations.Where(r => string.Equals(r.Member.ID, memberID, StringComparison.OrdinalIgnoreCase))];

    public IReadOnlyList<Reservation> FindAllForTitle(LibraryTitle title) =>
        [.. _reservations.Where(r => r.Title == title)];

    public IReadOnlyList<Reservation> FindAll() => [.. _reservations];
}
