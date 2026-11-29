using LibrarySystem.Application;
using LibrarySystem.Domain;
using LibrarySystem.Infrastructure;

namespace LibrarySystem.Cli;

/// <summary>Composition root: builds the object graph and fills it with sample data.</summary>
public sealed class LibrarySystemContext
{
    public LibrarySystemContext(DateTime today, Action<string> notificationSink)
    {
        Clock = new SimulatedClock(today.Date.AddHours(10));
        LibraryClock.Current = Clock;
        LibraryPolicy.Current = new LibraryPolicy();

        Notifications = new NotificationService(notificationSink);
        ReservationService = new ReservationService(Reservations, Copies, Notifications);
        Seed();
    }

    public SimulatedClock Clock { get; }
    public InMemoryMemberRepository Members { get; } = new();
    public InMemoryPhysicalCopyRepository Copies { get; } = new();
    public InMemoryLibraryTitleRepository Titles { get; } = new();
    public InMemoryReservationRepository Reservations { get; } = new();
    public Dictionary<string, Librarian> Librarians { get; } = new(StringComparer.OrdinalIgnoreCase);
    public NotificationService Notifications { get; }
    public ReservationService ReservationService { get; }
    public LoanFactory LoanFactory { get; } = new();

    private void Seed()
    {
        var alex = AddLibrarian("L1", "Alex Rivera");
        AddLibrarian("L2", "Sam Chen");

        var jordan = AddMember("M1", "Jordan Lee");
        AddMember("M2", "Taylor Kim");
        AddMember("M3", "Casey Patel", Member.SuspendedStatus);
        var morgan = AddMember("M4", "Morgan Diaz");    // will be at the 5-loan limit
        var riley = AddMember("M5", "Riley Brooks");    // will have an overdue loan

        var pragmatic = AddTitle(new Book("T1", "The Pragmatic Programmer", "Hunt & Thomas"), 45.00m, "C101", "C102");
        AddTitle(new Book("T2", "Applying UML and Patterns", "Craig Larman"), 60.00m, "C201");
        var dune = AddTitle(new Audiobook("T3", "Dune", "Frank Herbert"), 30.00m, "C301", "C302");
        AddTitle(new DVD("T4", "Hidden Figures", "Theodore Melfi"), 20.00m, "C401");
        var patterns = AddTitle(new Book("T5", "Design Patterns", "Gamma, Helm, Johnson, Vlissides"),
                                55.00m, "C501", "C502", "C503", "C504", "C505");

        DateTime today = Clock.Today;

        // Morgan has 5 current (not overdue) loans: at the borrowing limit (D3-02).
        foreach (var copy in patterns.Copies)
            LoanFactory.CreateLoan(morgan, copy, alex, today.AddDays(-3));

        // Riley borrowed an audiobook 30 days ago; 14-day loan period, so 16 days overdue.
        LoanFactory.CreateLoan(riley, Copies.FindById("C302")!, alex, today.AddDays(-30));

        // Jordan has one ordinary loan in good standing.
        LoanFactory.CreateLoan(jordan, Copies.FindById("C102")!, alex, today.AddDays(-5));

        _ = pragmatic;
        _ = dune;
    }

    private Librarian AddLibrarian(string id, string name)
    {
        var librarian = new Librarian(id, name);
        Librarians[id] = librarian;
        return librarian;
    }

    private Member AddMember(string id, string name, string status = Member.ActiveStatus)
    {
        var member = new Member(id, name, status);
        Members.Save(member);
        return member;
    }

    private LibraryTitle AddTitle(LibraryTitle title, decimal replacementCost, params string[] copyIds)
    {
        Titles.Add(title);
        foreach (string copyId in copyIds)
            Copies.Add(new PhysicalCopy(copyId, title, replacementCost));
        return title;
    }
}
