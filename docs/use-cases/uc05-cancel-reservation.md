# UC5: Cancel Reservation

| | |
|---|---|
| **Scope** | Library Management System |
| **Level** | User goal |
| **Primary Actor** | Member |
| **Detail** | Casual |

## Preconditions

- The Member is logged in (UC10).
- The Member has at least one Reservation that is Waiting or Ready for Pickup.

## Success Guarantee (Postconditions)

- The Reservation's status became Cancelled and it was removed from the Title's queue.
- If a Copy was on hold for this Reservation, it was passed to the next waiting Reservation (which became Ready for Pickup) or, if there was none, marked Available.

## Main Success Scenario

1. Member views their Reservations (View My Account, UC6) and selects one to cancel.
2. System asks the Member to confirm.
3. Member confirms.
4. System marks the Reservation Cancelled, removes it from the Title's queue, and confirms the cancellation.

## Extensions

- **3a.** Member does not confirm:
  1. Nothing changes. Use case ends.
- **4a.** The Reservation was Ready for Pickup (a Copy was on hold for it):
  1. If the Title has another waiting Reservation, System moves the hold to the earliest one and sets it to Ready for Pickup.
  2. Otherwise, System marks the Copy Available.
