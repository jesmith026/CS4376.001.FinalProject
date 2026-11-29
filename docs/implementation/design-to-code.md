# Mapping the Design to Code

The partial implementation covers the three use cases picked in D8-03: **Borrow Item**, **Return Item** and **Reserve Item**. It is a C# (.NET 10) class library with an interactive console front end and an xUnit test suite.

The rule applied throughout: **each message in an interaction diagram is a method call in code, with the same name on the same class, sent in the same order.** The only renaming is camelCase to PascalCase, which is the C# convention.

## Packages → namespaces

| DCD package | Namespace / folder | Contents |
|---|---|---|
| Controllers | `LibrarySystem.Controllers` (`src/LibrarySystem/Controllers/`) | `CheckoutController`, `CheckinController`, `ReservationController` |
| Application | `LibrarySystem.Application` (`src/LibrarySystem/Application/`) | `CheckoutSession`, `CheckoutResult`, `CheckoutFailure`, `CheckinSession`, `CheckinResult`, `CheckinFailure`, `ProposedCheckin`, `LoanFactory`, `ReservationService`, `NotificationService` |
| Domain | `LibrarySystem.Domain` (`src/LibrarySystem/Domain/`) | `LibraryTitle` ← `Book`/`Audiobook`/`DVD`, `PhysicalCopy`, `Member`, `Librarian`, `Loan`, `Charge`, `Reservation`, `Hold`, `LibraryPolicy` |
| Enumerations | `LibrarySystem.Enumerations` | `TitleStatus`, `ReservationStatus`, `HoldStatus`, `CopyAvailability`, `LoanStatus`, `CopyAdminStatus` (+ `CopyCondition`, `ResourceType`) |
| Infrastructure (Repositories) | `LibrarySystem.Infrastructure` | `I…Repository` interfaces + `InMemory…Repository` implementations |

The console app (`src/LibrarySystem.Cli`) plays the UI layer and the actor in the SSDs. Each command sends the SSD's system events to the matching controller.

## Use case realizations

### Borrow Item: SD 07.01 / SD 07.02

| Diagram message | Code |
|---|---|
| Librarian → `startCheckoutSession()` | `CheckoutController.StartCheckoutSession()` creates `CheckoutSession` |
| `identifyMember(memberID)` → `findById` | `CheckoutController.IdentifyMember` → `IMemberRepository.FindById` |
| `setMember(member)` → `checkBorrowingEligibility()` | `CheckoutSession.SetMember` → `Member.CheckBorrowingEligibility()` |
| `identifyCopy(copyID)` → `findById` → `addCopy(copy)` | `CheckoutController.IdentifyCopy` → `IPhysicalCopyRepository.FindById` → `CheckoutSession.AddCopy` |
| `canCheckoutTo(member)`, `addToCheckout(copy)` | `PhysicalCopy.CanCheckoutTo`, private `CheckoutSession.AddToCheckout` |
| `confirmCheckout()` → `confirm()` → «create» `CheckoutResult` | `CheckoutController.ConfirmCheckout` → `CheckoutSession.Confirm` |
| loop: `checkBorrowingEligibility()`, `canCheckoutTo(member)` | re-checked for every copy inside `Confirm` |
| ref Create Loan: `createLoan(...)` | `LoanFactory.CreateLoan(member, copy, librarian, date)` |
| `calculateDueDate(resourceType, date)`, `getDailyFineRate(resourceType)` | `LibraryPolicy.CalculateDueDate`, `LibraryPolicy.GetDailyFineRate` |
| «create»(member, copy, librarian, dueDate, dailyFineRate) → `markBorrowed()` | `new Loan(...)`; the constructor calls `PhysicalCopy.MarkBorrowed()` |
| opt [copy held for member] `fulfillReservation(member, copy)` | `ReservationService.FulfillReservation` |
| `addSuccess(loan)` / `addFailure(copy, reason)` | `CheckoutResult.AddSuccess` / `AddFailure` |

### Return Item: SD 07.03 / SD 07.04

| Diagram message | Code |
|---|---|
| `startCheckinSession()` → `create()` | `CheckinController.StartCheckinSession()` |
| `identifyCopy(copyID)` → `findById` → `addCopy(copy)` | `CheckinController.IdentifyCopy` → `CheckinSession.AddCopy` |
| `getActiveLoan()` → «create»(copy, loan) `ProposedCheckin` | `PhysicalCopy.GetActiveLoan()` → `new ProposedCheckin(copy, loan, today)` |
| [Copy not found] record identification failure | `IdentifyCopy` returns an `Ineligible` result |
| `assessReturn(copyID, condition, returnDate)` → `setReturnDetails(...)` | `CheckinController.AssessReturn` → `CheckinSession.SetReturnDetails` → `ProposedCheckin.SetAssessment` |
| `confirmReturns()` → `confirm()` → «create» `CheckinResult` | `CheckinController.ConfirmReturns` → `CheckinSession.Confirm` |
| `getReturnDetails()` | `ProposedCheckin.GetReturnDetails()` |
| ref Complete Loan: `completeLoan(returnDate)` | `Loan.CompleteLoan(returnDate)` |
| `recordReturnDate`, `calculateOverdueAmount`, `getFineRules`, `applyFineCap`, «create» `Charge`, `closeLoan`, `releaseBorrowedCopy` | same order inside `Loan.CompleteLoan`; `LibraryPolicy.GetFineRules`; `new Charge(...)`; `PhysicalCopy.ReleaseBorrowedCopy` |
| `updateCondition(condition)` | `PhysicalCopy.UpdateCondition` |
| `processReturnedCopy(copy)` | `ReservationService.ProcessReturnedCopy` (runs Assign Hold) |
| `addSuccess(completedLoan)` / `addFailure(copy, reason)` | `CheckinResult.AddSuccess` / `AddFailure` |

### Reserve Item: SD 07.05 / SD 07.06

| Diagram message | Code |
|---|---|
| Member → `reserveItem(memberID, titleID)` | `ReservationController.ReserveItem` |
| `findById(memberID)`, `findById(titleID)` | `IMemberRepository.FindById`, `ILibraryTitleRepository.FindById` |
| `createReservation(member, title)` | `ReservationService.CreateReservation` |
| `checkReservationEligibility()` | `Member.CheckReservationEligibility()` |
| «create»(member, title, timestamp) | `new Reservation(member, title, now)` |
| `addToReservationQueue(reservation)` | private `ReservationService.AddToReservationQueue` → `IReservationRepository.Save` |
| `findCopiesForTitle(title)`, loop `isAvailable()` | `IPhysicalCopyRepository.FindCopiesForTitle`, `PhysicalCopy.IsAvailable()` |
| ref Assign Hold: `assignHold(title, copy)` | `ReservationService.AssignHold` |
| `selectReservationByPriority(title)` | private `ReservationService.SelectReservationByPriority` (FIFO by `createdAt`, D5-01) |
| `getMember()`, `checkHoldEligibility()` | `Reservation.GetMember()`, `Member.CheckHoldEligibility()` |
| `assignCopy(copy, expirationDate)` → «create» `Hold` | `Reservation.AssignCopy` → `new Hold(reservation, copy, expirationDate)` |
| `markOnHold()`, `notifyHoldAvailable(member, hold)` | `PhysicalCopy.MarkOnHold()`, `NotificationService.NotifyHoldAvailable` |
| [Member ineligible] preserve priority, continue | `continue` in the loop; the reservation stays first in the queue |

## GRASP in the code

- **Controller**: the three controllers receive the system operations from the SSDs and delegate all business work.
- **Creator**: the controllers create their sessions; `CheckoutSession.Confirm` / `CheckinSession.Confirm` create their result objects; `Reservation` creates `Hold`; `Loan` creates its `Charge` (it records them and has the data to compute them).
- **Information Expert**: `Member` decides eligibility (it knows its status, loans and charges); `PhysicalCopy` decides `CanCheckoutTo` / `IsAvailable`; `Loan` works out its own overdue amount; `LibraryPolicy` owns loan periods, fine rates and limits.
- **Pure Fabrication / High Cohesion**: `LoanFactory`, `ReservationService`, `NotificationService` and the repositories keep policy lookups, queue rules, messaging and storage out of the domain classes.
- **Low Coupling / Protected Variations**: controllers and services depend on repository *interfaces*, so in-memory storage could be swapped for a database without touching them.
- **Polymorphism**: `Book`, `Audiobook` and `DVD` each supply `ResourceType`, which `LibraryPolicy` uses to pick the loan period (21/14/7 days) and fine rate ($0.25/$0.10/$0.50).

## Where the diagrams disagree, and what the code does

The code follows the interaction diagrams. Update the DCD (or the SDs) to match:

| Item | DCD | Sequence diagram / contract | Code |
|---|---|---|---|
| Loan completion method | `Loan.completeReturn(returnDate)` | SD 07.03/07.04 `completeLoan(returnDate)` | `CompleteLoan` |
| Confirm returns | `CheckinController.confirmReturn()` | SD 07.03 `confirmReturns()` | `ConfirmReturns` |
| Set return details | `CheckinSession.setReturnDetail(...)` | SD 07.03 `setReturnDetails(...)` | `SetReturnDetails` |
| `createLoan` parameters | `(member, copy, librarian, date)` | SD 07.02 also passes `policy` | DCD signature; factory reads the single `LibraryPolicy` |
| Private steps | missing | `recordReturnDate`, `applyFineCap`, `addToReservationQueue`, `selectReservationByPriority`, `addToCheckout`, `getFineRules` | private methods (`getFineRules` is public on `LibraryPolicy`) |
| Return types of `identifyMember` / `identifyCopy` | `EligibilityResult` / `PhysicalCopy` | SDs return accepted / failure(reason) | both return `EligibilityResult` (ok or reason) |
| `reserveItem` / `createReservation` return | `Reservation` | SD returns reservation **or** eligibilityFailure | `ReservationResult` (reservation + optional hold, or reason) |
| `processReturnedCopy` return | `void` | SD returns `processingResult` | returns the `Hold` assigned, or `null` |
| `ReservationRepository.save` | `save(member, title)` | — | `Save(Reservation)` |
| `findCopiesForTitle` parameter | `title: String` | SD passes `title` | `LibraryTitle` |
| Types without a box | `EligibilityResult`, `CopyCondition`, `ResourceType`, `FineRules`, `ReturnDetails`, `ReservationResult` | — | small classes/enums |
| Association-only attributes | Loan → Member/PhysicalCopy/Librarian, Hold → Reservation/PhysicalCopy | — | reference properties |
| `LibraryTitle.creator` | missing | requirement 2 (author/creator) | added `Creator` |
| `PhysicalCopy.condition` | only `updateCondition()` | contract processReturn | added `Condition` |
| Status names | `Active`/`Borrowed`/`Closed`/`Fulfilled` | contracts say `Pending`, `Checked Out`, `completed` | DCD enums |

## Not implemented (outside the three use cases)

`OverdueMonitor`, `Suspension`, `Payment` (charges stay unpaid), hold expiry processing (an expired hold blocks checkout but is not moved to the next member automatically), replacement charges for lost or destroyed items, and real email (notifications print to the console). `Member.membershipStatus` is stored rather than derived from suspensions.

## Running it

```bash
dotnet test                                   # 29 tests, one class per use case
dotnet run --project src/LibrarySystem.Cli    # interactive shell; type 'help'
```

Seed data: librarians `L1`, `L2`; members `M1` (one loan), `M2` (clean), `M3` (suspended), `M4` (at the 5-loan limit), `M5` (overdue audiobook); titles `T1`–`T5` with copies `C101`… (`T2` has a single copy, `C201`, which is handy for reservation demos).

Suggested demo:

```
checkout        M1, C201, (blank), y        # Borrow Item
reserve M2 T2                               # Reserve Item: queued, no copy free
date +25                                    # move the clock; C201 is now 4 days late
return          C201, (blank), (Enter x2), y  # Return Item: $1.00 fine, hold for M2, notification printed
checkout        M2, C201, (blank), y        # held copy goes to its reserver; reservation Fulfilled
list reservations / list charges / list members
```
