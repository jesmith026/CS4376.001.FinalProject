using LibrarySystem.Domain;
using LibrarySystem.Enumerations;

namespace LibrarySystem.Tests;

/// <summary>UC04 Reserve Item: SD 07.05 and SD 07.06, operation contract placeReservation.</summary>
public class ReserveItemTests
{
    private readonly TestLibrary _lib = new();

    [Fact]
    public void Reserving_an_unavailable_title_queues_a_reservation_without_a_hold()
    {
        var borrower = _lib.AddMember("M1");
        var member = _lib.AddMember("M2");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        _lib.Borrow(borrower, _lib.AddCopy(t, "C1"));

        var result = _lib.NewReservations().ReserveItem("M2", "T1");

        Assert.True(result.Succeeded);
        var r = result.Reservation!;
        Assert.Equal(ReservationStatus.Active, r.Status);
        Assert.Equal(_lib.Clock.Now, r.CreatedAt);
        Assert.Same(member, r.GetMember());
        Assert.Same(t, r.Title);
        Assert.Contains(r, member.Reservations);
        Assert.Contains(r, _lib.Reservations.FindAllForTitle(t));
        Assert.Null(result.Hold);
        Assert.True(r.IsAwaitingCopy);
        Assert.Empty(_lib.Notifications.Sent);
    }

    [Fact]
    public void Reserving_when_a_copy_is_available_assigns_a_hold_immediately()
    {
        var member = _lib.AddMember("M1");
        var t = _lib.AddTitle(new Audiobook("T1", "Audio", "A"));
        var copy = _lib.AddCopy(t, "C1");

        var result = _lib.NewReservations().ReserveItem("M1", "T1");

        Assert.NotNull(result.Hold);
        Assert.Same(copy, result.Hold.Copy);
        Assert.Equal(CopyAvailability.OnHold, copy.AvailabilityStatus);
        Assert.Single(_lib.Notifications.Sent);
        Assert.Same(member, result.Hold.Reservation.GetMember());
    }

    [Theory]
    [InlineData("NOPE", "T1", "Member NOPE not found")]
    [InlineData("M1", "NOPE", "Title NOPE not found")]
    public void Unknown_member_or_title_is_rejected(string memberId, string titleId, string expected)
    {
        _lib.AddMember("M1");
        _lib.AddTitle(new Book("T1", "Book", "A"));

        var result = _lib.NewReservations().ReserveItem(memberId, titleId);

        Assert.False(result.Succeeded);
        Assert.Contains(expected, result.FailureReason);
        Assert.Empty(_lib.Reservations.FindAll());
    }

    [Fact]
    public void Suspended_member_cannot_reserve()
    {
        _lib.AddMember("M1", Member.SuspendedStatus);
        _lib.AddTitle(new Book("T1", "Book", "A"));

        var result = _lib.NewReservations().ReserveItem("M1", "T1");

        Assert.False(result.Succeeded);
        Assert.Contains("Suspended", result.FailureReason);
        Assert.Empty(_lib.Reservations.FindAll());
    }

    [Fact]
    public void Holds_follow_first_come_first_served_order()
    {
        var borrower = _lib.AddMember("B");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        var c1 = _lib.AddCopy(t, "C1");
        var c2 = _lib.AddCopy(t, "C2");
        _lib.Borrow(borrower, c1);
        _lib.Borrow(borrower, c2);

        var members = new[] { "M1", "M2", "M3" }.Select(id => _lib.AddMember(id)).ToList();
        var reservations = members
            .Select(m => _lib.ReservationService.CreateReservation(m, t).Reservation!)
            .ToList();

        _lib.Return("C2");
        _lib.Return("C1");

        Assert.Same(c2, reservations[0].GetActiveHold()!.Copy);
        Assert.Same(c1, reservations[1].GetActiveHold()!.Copy);
        Assert.True(reservations[2].IsAwaitingCopy);
    }

    [Fact]
    public void Ineligible_member_is_skipped_but_keeps_queue_position()
    {
        var borrower = _lib.AddMember("B");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        var copy = _lib.AddCopy(t, "C1");
        _lib.Borrow(borrower, copy);

        // A reserves while active and is then suspended.
        var a = new Member("A", "Later suspended");
        _lib.Members.Save(a);
        var first = _lib.ReservationService.CreateReservation(a, t).Reservation!;
        var b = _lib.AddMember("M2");
        var second = _lib.ReservationService.CreateReservation(b, t).Reservation!;
        SuspendForTest(a);

        _lib.Return("C1");

        Assert.Null(first.GetActiveHold());
        Assert.True(first.IsAwaitingCopy);
        Assert.Same(copy, second.GetActiveHold()!.Copy);
    }

    [Fact]
    public void Title_availability_is_derived_from_its_copies()
    {
        var m = _lib.AddMember("M1");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        var copy = _lib.AddCopy(t, "C1");
        Assert.True(t.Availability);

        _lib.Borrow(m, copy);

        Assert.False(t.Availability);
    }

    // Member exposes no suspend operation (UC12 is not implemented), so the test sets the field through reflection.
    private static void SuspendForTest(Member member) =>
        typeof(Member).GetProperty(nameof(Member.MembershipStatus))!
            .SetValue(member, Member.SuspendedStatus);
}
