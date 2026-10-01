# UC6: View My Account

| | |
|---|---|
| **Scope** | Library Management System |
| **Level** | User goal |
| **Primary Actor** | Member |
| **Detail** | Casual |

## Preconditions

- The Member is logged in (UC10).

## Success Guarantee (Postconditions)

- None. This use case does not change system state.

## Main Success Scenario

1. Member asks to view their account.
2. System displays:
   - the account's status (Active or Suspended);
   - each open Loan, with its Title, copy ID, borrow date, and due date, and whether it is overdue;
   - each Reservation that is Waiting (with queue position) or Ready for Pickup.

## Extensions

- **2a.** Member has no open Loans or no active Reservations:
  1. System shows that section as empty.
- **2b.** Member wants to cancel a Reservation:
  1. Member cancels it with Cancel Reservation (UC5).

## Special Requirements

- Overdue Loans and Reservations that are Ready for Pickup are visually highlighted, since this is how a Member learns that a hold is waiting.
