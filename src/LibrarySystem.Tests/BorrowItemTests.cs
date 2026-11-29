using LibrarySystem.Domain;
using LibrarySystem.Enumerations;

namespace LibrarySystem.Tests;

/// <summary>UC02 Borrow Item: SD 07.01 and SD 07.02, operation contract checkoutItem.</summary>
public class BorrowItemTests
{
    private readonly TestLibrary _lib = new();

    [Fact]
    public void Checkout_creates_loan_with_policy_due_date_and_marks_copy_borrowed()
    {
        var member = _lib.AddMember("M1");
        var book = _lib.AddTitle(new Book("T1", "Book", "A"));
        var dvd = _lib.AddTitle(new DVD("T2", "Film", "B"));
        var bookCopy = _lib.AddCopy(book, "C1");
        var dvdCopy = _lib.AddCopy(dvd, "C2");

        var result = _lib.Checkout("M1", "C1", "C2");

        Assert.Empty(result.Failures);
        Assert.Equal(2, result.Successes.Count);

        Loan bookLoan = result.Successes.Single(l => l.Copy == bookCopy);
        Assert.Equal(LoanStatus.Active, bookLoan.Status);
        Assert.Equal(TestLibrary.Start.Date, bookLoan.CheckoutDate);
        Assert.Equal(TestLibrary.Start.Date.AddDays(21), bookLoan.DueDate);
        Assert.Equal(0.25m, bookLoan.DailyFineRate);
        Assert.Same(member, bookLoan.Member);
        Assert.Same(_lib.Librarian, bookLoan.Librarian);

        Loan dvdLoan = result.Successes.Single(l => l.Copy == dvdCopy);
        Assert.Equal(TestLibrary.Start.Date.AddDays(7), dvdLoan.DueDate);
        Assert.Equal(0.50m, dvdLoan.DailyFineRate);

        Assert.Equal(CopyAvailability.Borrowed, bookCopy.AvailabilityStatus);
        Assert.Contains(bookLoan, bookCopy.LoanHistory);
        Assert.Equal(2, member.ActiveLoans.Count());
    }

    [Fact]
    public void Unknown_member_is_rejected()
    {
        var c = _lib.NewCheckout();
        c.StartCheckoutSession();

        var result = c.IdentifyMember("NOPE");

        Assert.False(result.IsEligible);
        Assert.Contains("not found", result.Reason);
    }

    [Fact]
    public void Suspended_member_is_rejected()
    {
        _lib.AddMember("M1", Member.SuspendedStatus);
        var c = _lib.NewCheckout();
        c.StartCheckoutSession();

        var result = c.IdentifyMember("M1");

        Assert.False(result.IsEligible);
        Assert.Contains("Suspended", result.Reason);
    }

    [Fact]
    public void Member_with_overdue_item_is_rejected()
    {
        var m = _lib.AddMember("M1");
        var t = _lib.AddTitle(new DVD("T1", "Film", "B"));
        _lib.Borrow(m, _lib.AddCopy(t, "C1"), TestLibrary.Start.AddDays(-10)); // due 7 days after

        var c = _lib.NewCheckout();
        c.StartCheckoutSession();
        var result = c.IdentifyMember("M1");

        Assert.False(result.IsEligible);
        Assert.Contains("overdue", result.Reason);
    }

    [Fact]
    public void Borrowing_limit_is_enforced_during_confirm()
    {
        LibraryPolicy.Current.MaxBorrowingLimit = 2;
        var m = _lib.AddMember("M1");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        _lib.Borrow(m, _lib.AddCopy(t, "C0"));
        _lib.AddCopy(t, "C1");
        var c3 = _lib.AddCopy(t, "C2");

        var result = _lib.Checkout("M1", "C1", "C2");

        Assert.Single(result.Successes);
        var failure = Assert.Single(result.Failures);
        Assert.Same(c3, failure.Copy);
        Assert.Contains("limit", failure.Reason);
        Assert.Equal(CopyAvailability.Available, c3.AvailabilityStatus); // failed copy unchanged
        Assert.Empty(c3.LoanHistory);
    }

    [Fact]
    public void Copy_already_borrowed_is_not_added()
    {
        var other = _lib.AddMember("M2");
        _lib.AddMember("M1");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        _lib.Borrow(other, _lib.AddCopy(t, "C1"));

        var c = _lib.NewCheckout();
        c.StartCheckoutSession();
        c.IdentifyMember("M1");
        var result = c.IdentifyCopy("C1");

        Assert.False(result.IsEligible);
        Assert.Contains("already checked out", result.Reason);
    }

    [Fact]
    public void Unknown_copy_is_not_added()
    {
        _lib.AddMember("M1");
        var c = _lib.NewCheckout();
        c.StartCheckoutSession();
        c.IdentifyMember("M1");

        Assert.False(c.IdentifyCopy("NOPE").IsEligible);
    }

    [Fact]
    public void Copy_on_hold_for_another_member_cannot_be_borrowed()
    {
        var reserver = _lib.AddMember("M1");
        _lib.AddMember("M2");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        _lib.AddCopy(t, "C1");
        _lib.ReservationService.CreateReservation(reserver, t); // copy free -> hold for M1

        var c = _lib.NewCheckout();
        c.StartCheckoutSession();
        c.IdentifyMember("M2");
        var result = c.IdentifyCopy("C1");

        Assert.False(result.IsEligible);
        Assert.Contains("on hold for another member", result.Reason);
    }

    [Fact]
    public void Checking_out_a_copy_held_for_the_member_fulfills_the_reservation()
    {
        var reserver = _lib.AddMember("M1");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        var copy = _lib.AddCopy(t, "C1");
        var reservation = _lib.ReservationService.CreateReservation(reserver, t).Reservation!;
        var hold = reservation.GetActiveHold()!;

        var result = _lib.Checkout("M1", "C1");

        Assert.Single(result.Successes);
        Assert.Equal(ReservationStatus.Fulfilled, reservation.Status);
        Assert.Equal(HoldStatus.Fulfilled, hold.Status);
        Assert.Equal(CopyAvailability.Borrowed, copy.AvailabilityStatus);
    }

    [Fact]
    public void Expired_hold_does_not_allow_checkout()
    {
        var reserver = _lib.AddMember("M1");
        var t = _lib.AddTitle(new Book("T1", "Book", "A"));
        _lib.AddCopy(t, "C1");
        _lib.ReservationService.CreateReservation(reserver, t);
        _lib.Clock.AdvanceDays(4); // hold lasts 3 days

        var c = _lib.NewCheckout();
        c.StartCheckoutSession();
        c.IdentifyMember("M1");
        var result = c.IdentifyCopy("C1");

        Assert.False(result.IsEligible);
        Assert.Contains("expired", result.Reason);
    }
}
