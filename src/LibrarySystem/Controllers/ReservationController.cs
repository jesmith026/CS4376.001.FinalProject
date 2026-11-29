using LibrarySystem.Application;
using LibrarySystem.Domain;
using LibrarySystem.Infrastructure;

namespace LibrarySystem.Controllers;

/// <summary>Reserve Item (UC04, SD 07.05). Run by the member (self-service, D1-01).</summary>
public class ReservationController(
    IMemberRepository memberRepository,
    ILibraryTitleRepository libraryTitleRepository,
    ReservationService reservationService)
{
    public ReservationResult ReserveItem(string memberID, string titleID)
    {
        Member? member = memberRepository.FindById(memberID);
        LibraryTitle? title = libraryTitleRepository.FindById(titleID);

        if (member is null)
            return ReservationResult.Failure($"Member {memberID} not found.");
        if (title is null)
            return ReservationResult.Failure($"Title {titleID} not found.");

        return reservationService.CreateReservation(member, title);
    }
}
