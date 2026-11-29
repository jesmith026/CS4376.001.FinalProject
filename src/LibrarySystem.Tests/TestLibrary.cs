using LibrarySystem.Application;
using LibrarySystem.Controllers;
using LibrarySystem.Domain;
using LibrarySystem.Infrastructure;

namespace LibrarySystem.Tests;

/// <summary>A fresh in-memory library for each test, with a fixed simulated date.</summary>
public sealed class TestLibrary
{
    public static readonly DateTime Start = new(2026, 3, 2, 9, 0, 0);

    public TestLibrary()
    {
        Clock = new SimulatedClock(Start);
        LibraryClock.Current = Clock;
        LibraryPolicy.Current = new LibraryPolicy();
        Notifications = new NotificationService();
        ReservationService = new ReservationService(Reservations, Copies, Notifications);
    }

    public SimulatedClock Clock { get; }
    public InMemoryMemberRepository Members { get; } = new();
    public InMemoryPhysicalCopyRepository Copies { get; } = new();
    public InMemoryLibraryTitleRepository Titles { get; } = new();
    public InMemoryReservationRepository Reservations { get; } = new();
    public NotificationService Notifications { get; }
    public ReservationService ReservationService { get; }
    public LoanFactory LoanFactory { get; } = new();
    public Librarian Librarian { get; } = new("L1", "Test Librarian");

    public Member AddMember(string id, string status = Member.ActiveStatus)
    {
        var m = new Member(id, $"Member {id}", status);
        Members.Save(m);
        return m;
    }

    public T AddTitle<T>(T title) where T : LibraryTitle
    {
        Titles.Add(title);
        return title;
    }

    public PhysicalCopy AddCopy(LibraryTitle title, string copyId, decimal replacementCost = 40m)
    {
        var c = new PhysicalCopy(copyId, title, replacementCost);
        Copies.Add(c);
        return c;
    }

    public Loan Borrow(Member member, PhysicalCopy copy, DateTime? on = null) =>
        LoanFactory.CreateLoan(member, copy, Librarian, (on ?? Clock.Today));

    public CheckoutController NewCheckout() =>
        new(Librarian, Members, Copies, LoanFactory, ReservationService);

    public CheckinController NewCheckin() => new(Copies, ReservationService);

    public ReservationController NewReservations() => new(Members, Titles, ReservationService);

    /// <summary>Runs a full checkout session (SD 07.01) for one member and the given copies.</summary>
    public CheckoutResult Checkout(string memberId, params string[] copyIds)
    {
        var c = NewCheckout();
        c.StartCheckoutSession();
        Assert.True(c.IdentifyMember(memberId).IsEligible);
        foreach (var id in copyIds) c.IdentifyCopy(id);
        return c.ConfirmCheckout();
    }

    /// <summary>Runs a full return session (SD 07.03) with default assessment.</summary>
    public CheckinResult Return(params string[] copyIds)
    {
        var c = NewCheckin();
        c.StartCheckinSession();
        foreach (var id in copyIds) Assert.True(c.IdentifyCopy(id).IsEligible);
        return c.ConfirmReturns();
    }
}
