using LibrarySystem.Domain;

namespace LibrarySystem.Infrastructure;

public interface IReservationRepository
{
    void Save(Reservation reservation);
    IReadOnlyList<Reservation> FindAllForMember(string memberID);
    IReadOnlyList<Reservation> FindAllForTitle(LibraryTitle title);
    IReadOnlyList<Reservation> FindAll();
}
