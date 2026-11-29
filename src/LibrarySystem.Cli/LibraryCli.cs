using LibrarySystem.Application;
using LibrarySystem.Controllers;
using LibrarySystem.Domain;
using LibrarySystem.Enumerations;

namespace LibrarySystem.Cli;

/// <summary>
/// Interactive shell. Each command acts as the UI layer for one SSD: it sends the system
/// events to the matching controller in order and prints the replies.
/// </summary>
internal sealed class LibraryCli(LibrarySystemContext ctx)
{
    private Librarian _librarian = ctx.Librarians["L1"];

    public void Run()
    {
        Console.WriteLine("Library Management System (partial implementation)");
        Console.WriteLine("Use cases: Borrow Item, Return Item, Reserve Item. Type 'help' for commands.");
        PrintDate();

        while (true)
        {
            string? line = Prompt($"{_librarian.ID}> ");
            if (line is null) break;
            string[] args = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (args.Length == 0) continue;

            try
            {
                switch (args[0].ToLowerInvariant())
                {
                    case "help" or "?": PrintHelp(); break;
                    case "quit" or "exit": return;
                    case "as": SwitchLibrarian(args); break;
                    case "date": ChangeDate(args); break;
                    case "checkout" or "borrow": Checkout(); break;
                    case "return" or "checkin": Return(); break;
                    case "reserve": Reserve(args); break;
                    case "list" or "ls": List(args); break;
                    default: Console.WriteLine($"Unknown command '{args[0]}'. Type 'help'."); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    // ----- Borrow Item (UC02 / SD 07.01) -------------------------------------------------

    private void Checkout()
    {
        var controller = new CheckoutController(_librarian, ctx.Members, ctx.Copies, ctx.LoanFactory, ctx.ReservationService);
        controller.StartCheckoutSession();
        Console.WriteLine($"Checkout session started by librarian {_librarian}.");

        string? memberId = Prompt("  Member ID: ");
        if (string.IsNullOrWhiteSpace(memberId)) { Console.WriteLine("  Checkout cancelled."); return; }

        EligibilityResult memberResult = controller.IdentifyMember(memberId);
        if (!memberResult.IsEligible) { Console.WriteLine($"  REJECTED: {memberResult.Reason}"); return; }
        Console.WriteLine($"  Member accepted: {ctx.Members.FindById(memberId)}");

        Console.WriteLine("  Scan copy IDs (blank line to finish):");
        int added = 0;
        while (true)
        {
            string? copyId = Prompt("    Copy ID: ");
            if (string.IsNullOrWhiteSpace(copyId)) break;
            EligibilityResult copyResult = controller.IdentifyCopy(copyId);
            if (copyResult.IsEligible) { added++; Console.WriteLine($"    Added {ctx.Copies.FindById(copyId)}."); }
            else Console.WriteLine($"    Not added: {copyResult.Reason}");
        }

        if (added == 0) { Console.WriteLine("  No copies to check out. Checkout cancelled."); return; }
        if (!Confirm("  Confirm checkout?")) { Console.WriteLine("  Checkout cancelled. Nothing was changed."); return; }

        CheckoutResult result = controller.ConfirmCheckout();
        foreach (Loan loan in result.Successes)
            Console.WriteLine($"  CHECKED OUT {loan.Copy} as loan {loan.LoanID}, due {loan.DueDate:yyyy-MM-dd} (${loan.DailyFineRate:0.00}/day if late).");
        foreach (CheckoutFailure failure in result.Failures)
            Console.WriteLine($"  FAILED {failure.Copy.CopyID}: {failure.Reason}");
    }

    // ----- Return Item (UC03 / SD 07.03) -------------------------------------------------

    private void Return()
    {
        var controller = new CheckinController(ctx.Copies, ctx.ReservationService);
        CheckinSession session = controller.StartCheckinSession();
        Console.WriteLine($"Return session started by librarian {_librarian}.");

        Console.WriteLine("  Scan returned copy IDs (blank line to finish):");
        while (true)
        {
            string? copyId = Prompt("    Copy ID: ");
            if (string.IsNullOrWhiteSpace(copyId)) break;
            EligibilityResult r = controller.IdentifyCopy(copyId);
            if (!r.IsEligible) { Console.WriteLine($"    Not identified: {r.Reason}"); continue; }
            Loan loan = session.Find(copyId)!.Loan;
            Console.WriteLine($"    {loan.Copy}: borrowed by {loan.Member}, checked out {loan.CheckoutDate:yyyy-MM-dd}, due {loan.DueDate:yyyy-MM-dd}.");
        }

        if (session.ProposedReturns.Count == 0) { Console.WriteLine("  No copies to return. Session ended."); return; }

        Console.WriteLine("  Assess each copy (press Enter to accept the default):");
        foreach (ProposedCheckin proposed in session.ProposedReturns)
        {
            CopyCondition condition = ReadCondition($"    {proposed.Copy.CopyID} condition [good|minor|destroyed] (good): ");
            DateTime? returnDate = ReadDate($"    {proposed.Copy.CopyID} effective return date ({proposed.EffectiveReturnDate:yyyy-MM-dd}): ");
            controller.AssessReturn(proposed.Copy.CopyID, condition, returnDate);
        }

        if (!Confirm("  Confirm returns?")) { Console.WriteLine("  Returns cancelled. Nothing was changed."); return; }

        CheckinResult result = controller.ConfirmReturns();
        foreach (Loan loan in result.Successes)
        {
            Console.WriteLine($"  RETURNED {loan.Copy} (loan {loan.LoanID}) on {loan.ReturnDate:yyyy-MM-dd}.");
            foreach (Charge c in loan.Charges)
                Console.WriteLine($"    Charge {c.ChargeID} to {loan.Member}: ${c.Amount:0.00} ({c.Reason})");
            Hold? hold = loan.Copy.GetActiveHold();
            string next = hold is not null
                ? $"OnHold for {hold.Reservation.Member} until {hold.ExpirationDate:yyyy-MM-dd}"
                : loan.Copy.AvailabilityStatus.ToString();
            Console.WriteLine($"    Copy is now: {next}");
        }
        foreach (CheckinFailure failure in result.Failures)
            Console.WriteLine($"  FAILED {failure.Copy.CopyID}: {failure.Reason}");
    }

    // ----- Reserve Item (UC04 / SD 07.05) ------------------------------------------------

    private void Reserve(string[] args)
    {
        string? memberId = args.Length > 1 ? args[1] : Prompt("  Member ID: ");
        string? titleId = args.Length > 2 ? args[2] : Prompt("  Title ID: ");
        if (string.IsNullOrWhiteSpace(memberId) || string.IsNullOrWhiteSpace(titleId)) return;

        var controller = new ReservationController(ctx.Members, ctx.Titles, ctx.ReservationService);
        ReservationResult result = controller.ReserveItem(memberId, titleId);

        if (!result.Succeeded) { Console.WriteLine($"  REJECTED: {result.FailureReason}"); return; }

        Reservation r = result.Reservation!;
        int position = ctx.Reservations.FindAllForTitle(r.Title)
            .Where(x => x.IsAwaitingCopy).OrderBy(x => x.CreatedAt).ToList().IndexOf(r) + 1;
        Console.WriteLine($"  RESERVED {r.ReservationID}: \"{r.Title.Name}\" for {r.Member} at {r.CreatedAt:yyyy-MM-dd HH:mm}.");
        if (result.Hold is { } hold)
            Console.WriteLine($"  A copy was free: {hold.Copy.CopyID} put on hold for {hold.Reservation.Member} until {hold.ExpirationDate:yyyy-MM-dd}.");
        if (position > 0)
            Console.WriteLine($"  Queue position: {position}.");
    }

    // ----- Support commands -------------------------------------------------------------

    private void SwitchLibrarian(string[] args)
    {
        if (args.Length < 2 || !ctx.Librarians.TryGetValue(args[1], out var librarian))
        {
            Console.WriteLine($"Usage: as <librarianId>  (known: {string.Join(", ", ctx.Librarians.Keys)})");
            return;
        }
        _librarian = librarian;
        Console.WriteLine($"Now acting as librarian {_librarian}.");
    }

    private void ChangeDate(string[] args)
    {
        if (args.Length > 1)
        {
            if (args[1].StartsWith('+') && int.TryParse(args[1][1..], out int days)) ctx.Clock.AdvanceDays(days);
            else if (DateTime.TryParse(args[1], out DateTime date)) ctx.Clock.SetDate(date);
            else { Console.WriteLine("Usage: date [yyyy-mm-dd | +days]"); return; }
        }
        PrintDate();
    }

    private void PrintDate() => Console.WriteLine($"Simulated date: {ctx.Clock.Today:yyyy-MM-dd (ddd)}");

    private void List(string[] args)
    {
        string what = args.Length > 1 ? args[1].ToLowerInvariant() : "";
        DateTime today = ctx.Clock.Today;
        switch (what)
        {
            case "titles":
                foreach (var t in ctx.Titles.FindAll())
                    Console.WriteLine($"  {t.TitleID,-4} {t.ResourceType,-9} {t.Name,-30} {t.Creator,-32} " +
                                      $"{t.Copies.Count(c => c.IsAvailable())}/{t.Copies.Count} available");
                break;
            case "copies":
                foreach (var c in ctx.Copies.FindAll())
                    Console.WriteLine($"  {c.CopyID,-5} {c.Title.TitleID,-4} {c.Title.Name,-30} {c.AvailabilityStatus,-11} {c.AdministrativeStatus,-8} {c.Condition,-19} ${c.ReplacementCost:0.00}");
                break;
            case "members":
                foreach (var m in ctx.Members.FindAll())
                {
                    var e = m.CheckBorrowingEligibility();
                    Console.WriteLine($"  {m.ID,-3} {m.Name,-14} {m.MembershipStatus,-9} loans={m.ActiveLoans.Count(),-2} owes=${m.OutstandingBalance:0.00}  " +
                                      (e.IsEligible ? "can borrow" : $"cannot borrow: {e.Reason}"));
                }
                break;
            case "loans":
                foreach (var l in ctx.Members.FindAll().SelectMany(m => m.Loans).OrderBy(l => l.LoanID))
                    Console.WriteLine($"  {l.LoanID} {l.Copy.CopyID,-5} {l.Member.ID,-3} out {l.CheckoutDate:yyyy-MM-dd} due {l.DueDate:yyyy-MM-dd} " +
                                      $"{l.Status,-6}" + (l.ReturnDate is { } rd ? $" returned {rd:yyyy-MM-dd}" : "") +
                                      (l.IsOverdue ? $" OVERDUE {l.DaysOverdue}d" : ""));
                break;
            case "reservations":
                foreach (var r in ctx.Reservations.FindAll())
                    Console.WriteLine($"  {r.ReservationID} {r.Member.ID,-3} {r.Title.TitleID,-4} {r.Title.Name,-30} {r.CreatedAt:yyyy-MM-dd HH:mm:ss} {r.Status}" +
                                      (r.GetActiveHold() is { } h ? $" (holding {h.Copy.CopyID})" : r.IsAwaitingCopy ? " (waiting)" : ""));
                break;
            case "holds":
                foreach (var h in ctx.Copies.FindAll().SelectMany(c => c.Holds))
                    Console.WriteLine($"  {h.Copy.CopyID,-5} for {h.Reservation.Member.ID,-3} ({h.Reservation.ReservationID}) expires {h.ExpirationDate:yyyy-MM-dd} {h.Status}" +
                                      (h.Status == HoldStatus.Active && h.IsExpired(today) ? " (past expiry)" : ""));
                break;
            case "charges":
                foreach (var c in ctx.Members.FindAll().SelectMany(m => m.Charges))
                    Console.WriteLine($"  {c.ChargeID} {c.Loan.Member.ID,-3} loan {c.Loan.LoanID} ${c.Amount:0.00} {(c.IsPaid ? "paid" : "unpaid")}  {c.Reason}");
                break;
            default:
                Console.WriteLine("Usage: list titles|copies|members|loans|reservations|holds|charges");
                return;
        }
    }

    private static void PrintHelp()
    {
        Console.WriteLine("""
          Use cases
            checkout                       Borrow Item: member ID, then copy IDs, then confirm
            return                         Return Item: copy IDs, condition/date per copy, then confirm
            reserve <memberId> <titleId>   Reserve Item (member self-service)
          Support
            list titles|copies|members|loans|reservations|holds|charges
            as <librarianId>               switch acting librarian (L1, L2)
            date [yyyy-mm-dd | +days]      show or move the simulated date
            help, quit
          """);
    }

    private static string? Prompt(string text)
    {
        Console.Write(text);
        string? line = Console.IsInputRedirected ? Console.ReadLine() : ReadLineFromKeyboard();
        if (line is null) { Console.WriteLine(); return null; }
        if (Console.IsInputRedirected) Console.WriteLine(line);
        return line.Trim();
    }

    /// <summary>
    /// Reads a line key by key. Console.ReadLine relies on the terminal's settings to recognise
    /// backspace, and some terminals send a different code, so deleted characters stayed in the
    /// input. Here both backspace codes (BS 0x08 and DEL 0x7F) are handled explicitly.
    /// </summary>
    private static string? ReadLineFromKeyboard()
    {
        var buffer = new System.Text.StringBuilder();
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter || key.KeyChar is '\r' or '\n')
            {
                Console.WriteLine();
                return buffer.ToString();
            }

            if (key.Key == ConsoleKey.Backspace || key.KeyChar is '\b' or '\x7f')
            {
                if (buffer.Length > 0)
                {
                    buffer.Length--;
                    Console.Write("\b \b");
                }
                continue;
            }

            // Ctrl+D on an empty line ends the session, like EOF.
            if (key.KeyChar == '\x04' && buffer.Length == 0)
                return null;

            // Ignore arrows, function keys and other control input; keep printable characters.
            if (!char.IsControl(key.KeyChar))
            {
                buffer.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }
    }

    private static bool Confirm(string text) =>
        (Prompt($"{text} [y/N]: ") ?? "").StartsWith("y", StringComparison.OrdinalIgnoreCase);

    private static CopyCondition ReadCondition(string text)
    {
        while (true)
        {
            string input = (Prompt(text) ?? "").ToLowerInvariant();
            switch (input)
            {
                case "" or "good": return CopyCondition.Good;
                case "minor" or "damaged": return CopyCondition.MinorDamage;
                case "destroyed" or "beyond": return CopyCondition.DamagedBeyondRepair;
                default: Console.WriteLine("    Enter good, minor or destroyed."); break;
            }
        }
    }

    private static DateTime? ReadDate(string text)
    {
        while (true)
        {
            string input = Prompt(text) ?? "";
            if (input.Length == 0) return null;
            if (DateTime.TryParse(input, out DateTime date)) return date;
            Console.WriteLine("    Enter a date as yyyy-mm-dd.");
        }
    }
}
