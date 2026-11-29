using LibrarySystem.Domain;
using LibrarySystem.Enumerations;

namespace LibrarySystem.Tests;

/// <summary>UC03 Return Item: SD 07.03 and SD 07.04, operation contract processReturn.</summary>
public class ReturnItemTests
{
    private readonly TestLibrary _lib = new();

    [Fact]
    public void On_time_return_closes_loan_without_charge_and_makes_copy_available()
    {
        var m = _lib.AddMember("M1");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        var copy = _lib.AddCopy(t, "C1");
        var loan = _lib.Borrow(m, copy);
        _lib.Clock.AdvanceDays(5);

        var result = _lib.Return("C1");

        Assert.Same(loan, Assert.Single(result.Successes));
        Assert.Equal(LoanStatus.Closed, loan.Status);
        Assert.Equal(_lib.Clock.Today, loan.ReturnDate);
        Assert.Empty(loan.Charges);
        Assert.Equal(CopyAvailability.Available, copy.AvailabilityStatus);
        Assert.Null(copy.GetActiveLoan());
    }

    [Fact]
    public void Late_return_creates_fine_charge_starting_the_day_after_due_date()
    {
        var m = _lib.AddMember("M1");
        var t = _lib.AddTitle(new DVD("T1", "Film", "A"));
        var loan = _lib.Borrow(m, _lib.AddCopy(t, "C1"));
        _lib.Clock.AdvanceDays(7 + 4); // 4 days late

        _lib.Return("C1");

        var charge = Assert.Single(loan.Charges);
        Assert.Equal(4 * 0.50m, charge.Amount);
        Assert.Contains(charge, m.Charges);
        Assert.Equal(2.00m, m.OutstandingBalance);
    }

    [Fact]
    public void Return_on_due_date_is_not_overdue()
    {
        var m = _lib.AddMember("M1");
        var t = _lib.AddTitle(new DVD("T1", "Film", "A"));
        var loan = _lib.Borrow(m, _lib.AddCopy(t, "C1"));
        _lib.Clock.AdvanceDays(7);

        _lib.Return("C1");

        Assert.Empty(loan.Charges);
    }

    [Fact]
    public void Fine_is_capped_at_replacement_cost()
    {
        var m = _lib.AddMember("M1");
        var t = _lib.AddTitle(new DVD("T1", "Film", "A"));
        var loan = _lib.Borrow(m, _lib.AddCopy(t, "C1", replacementCost: 5m));
        _lib.Clock.AdvanceDays(7 + 100); // $50 uncapped

        _lib.Return("C1");

        Assert.Equal(5m, Assert.Single(loan.Charges).Amount);
    }

    [Fact]
    public void Effective_return_date_from_assessment_is_used_for_the_fine()
    {
        var m = _lib.AddMember("M1");
        var t = _lib.AddTitle(new DVD("T1", "Film", "A"));
        var loan = _lib.Borrow(m, _lib.AddCopy(t, "C1"));
        _lib.Clock.AdvanceDays(20);

        var c = _lib.NewCheckin();
        c.StartCheckinSession();
        c.IdentifyCopy("C1");
        Assert.True(c.AssessReturn("C1", CopyCondition.Good, TestLibrary.Start.AddDays(7))); // dropped in book-drop on time
        c.ConfirmReturns();

        Assert.Equal(TestLibrary.Start.Date.AddDays(7), loan.ReturnDate);
        Assert.Empty(loan.Charges);
    }

    [Fact]
    public void Copy_without_active_loan_is_an_identification_failure()
    {
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        _lib.AddCopy(t, "C1");
        var c = _lib.NewCheckin();
        c.StartCheckinSession();

        var result = c.IdentifyCopy("C1");

        Assert.False(result.IsEligible);
        Assert.Contains("no active loan", result.Reason);
    }

    [Fact]
    public void Unknown_copy_is_an_identification_failure()
    {
        var c = _lib.NewCheckin();
        c.StartCheckinSession();

        Assert.Contains("not found", c.IdentifyCopy("NOPE").Reason);
    }

    [Fact]
    public void Future_return_date_fails_and_leaves_records_unchanged()
    {
        var m = _lib.AddMember("M1");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        var copy = _lib.AddCopy(t, "C1");
        var loan = _lib.Borrow(m, copy);

        var c = _lib.NewCheckin();
        c.StartCheckinSession();
        c.IdentifyCopy("C1");
        c.AssessReturn("C1", CopyCondition.Good, _lib.Clock.Today.AddDays(1));
        var result = c.ConfirmReturns();

        Assert.Empty(result.Successes);
        Assert.Contains("future", Assert.Single(result.Failures).Reason);
        Assert.Equal(LoanStatus.Active, loan.Status);
        Assert.Null(loan.ReturnDate);
        Assert.Equal(CopyAvailability.Borrowed, copy.AvailabilityStatus);
    }

    [Fact]
    public void Return_assigns_hold_to_the_earliest_reservation_and_notifies()
    {
        var borrower = _lib.AddMember("M1");
        var first = _lib.AddMember("M2");
        var second = _lib.AddMember("M3");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        var copy = _lib.AddCopy(t, "C1");
        _lib.Borrow(borrower, copy);
        var r1 = _lib.ReservationService.CreateReservation(first, t).Reservation!;
        _lib.Clock.AdvanceDays(1);
        var r2 = _lib.ReservationService.CreateReservation(second, t).Reservation!;

        _lib.Return("C1");

        Assert.Equal(CopyAvailability.OnHold, copy.AvailabilityStatus);
        var hold = r1.GetActiveHold();
        Assert.NotNull(hold);
        Assert.Same(copy, hold.Copy);
        Assert.Equal(_lib.Clock.Today.AddDays(3), hold.ExpirationDate);
        Assert.True(r2.IsAwaitingCopy);
        Assert.Contains("M2", Assert.Single(_lib.Notifications.Sent));
    }

    [Fact]
    public void Copy_damaged_beyond_repair_leaves_circulation_and_gets_no_hold()
    {
        var borrower = _lib.AddMember("M1");
        var waiting = _lib.AddMember("M2");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        var copy = _lib.AddCopy(t, "C1");
        _lib.Borrow(borrower, copy);
        var reservation = _lib.ReservationService.CreateReservation(waiting, t).Reservation!;

        var c = _lib.NewCheckin();
        c.StartCheckinSession();
        c.IdentifyCopy("C1");
        c.AssessReturn("C1", CopyCondition.DamagedBeyondRepair);
        c.ConfirmReturns();

        Assert.Equal(CopyAdminStatus.Removed, copy.AdministrativeStatus);
        Assert.Equal(CopyAvailability.Unavailable, copy.AvailabilityStatus);
        Assert.True(reservation.IsAwaitingCopy);
    }

    [Fact]
    public void One_failed_return_does_not_affect_others_in_the_session()
    {
        var m = _lib.AddMember("M1");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        var good = _lib.Borrow(m, _lib.AddCopy(t, "C1"));
        var bad = _lib.Borrow(m, _lib.AddCopy(t, "C2"));
        _lib.Clock.AdvanceDays(1);

        var c = _lib.NewCheckin();
        c.StartCheckinSession();
        c.IdentifyCopy("C1");
        c.IdentifyCopy("C2");
        c.AssessReturn("C2", CopyCondition.Good, TestLibrary.Start.AddDays(-5)); // before checkout
        var result = c.ConfirmReturns();

        Assert.Same(good, Assert.Single(result.Successes));
        Assert.Equal("C2", Assert.Single(result.Failures).Copy.CopyID);
        Assert.Equal(LoanStatus.Closed, good.Status);
        Assert.Equal(LoanStatus.Active, bad.Status);
    }
}
