# UC3: Return Item

| | |
|---|---|
| **Scope** | Library Management System |
| **Level** | User goal |
| **Primary Actor** | Member |
| **Detail** | Fully dressed |

## Stakeholders and Interests

- **Member:** wants the return recorded right away so the item no longer counts against them.
- **Library:** wants returned Copies made available (or held) immediately, and wants late returns recorded.
- **Members with Reservations:** want a returned Copy of a Title they reserved held for them, in queue order.

## Preconditions

- The Member is logged in (UC10).
- The Member has at least one open Loan.

## Success Guarantee (Postconditions)

- The Loan for each returned Copy was closed with today as its return date.
- Any Loan returned after its due date was marked as returned late.
- Each returned Copy is either:
  - Available, if its Title has no waiting Reservations; or
  - On Hold for the Member with the earliest waiting Reservation on its Title, and that Reservation's status became Ready for Pickup.

## Main Success Scenario

1. Member starts a return.
2. Member enters the copy ID of an item to return.
3. System finds the Member's open Loan for that Copy, records today as the return date, and closes the Loan.
4. System finds no waiting Reservations for the Copy's Title and marks the Copy Available.
5. System confirms the return.

   *Member repeats steps 2 through 5 until done.*

## Extensions

- **2a.** Copy ID is not found:
  1. System reports the invalid ID. Member re-enters it (return to step 2).
- **3a.** Copy is not on loan to this Member:
  1. System refuses the return and says the Copy is not on loan to them. Return to step 2.
- **3b.** The return is after the Loan's due date:
  1. System marks the Loan as returned late and tells the Member it was overdue. Continue at step 4.
- **4a.** The Copy's Title has one or more waiting Reservations:
  1. System places the Copy On Hold for the Member whose Reservation is earliest in the queue.
  2. System sets that Reservation's status to Ready for Pickup. That Member will see it in View My Account (UC6).
  3. Continue at step 5.

## Special Requirements

- The confirmation never reveals which Member a Copy is now held for.

## Frequency of Occurrence

- Continuous, about as often as Borrow Item.

## Open Issues

- Can a Member return a Copy borrowed by someone else (for example, a family member's book)? Currently no (3a).
