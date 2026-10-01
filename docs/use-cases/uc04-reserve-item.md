# UC4: Reserve Item

| | |
|---|---|
| **Scope** | Library Management System |
| **Level** | User goal |
| **Primary Actor** | Member |
| **Detail** | Fully dressed |

## Stakeholders and Interests

- **Member:** wants a place in line for a Title that is not currently available, and wants to know where they stand.
- **Library:** wants reservations handled fairly (first come, first served) and wants to avoid pointless reservations for Titles that are already available.

## Preconditions

- The Member is logged in (UC10).
- The Member has found the Title they want, typically with Search Catalog (UC1).

## Success Guarantee (Postconditions)

- A Reservation was created and associated with the Member and the Title.
- The Reservation's status is Waiting and its request date is today.
- The Reservation was added to the end of the Title's reservation queue.

## Main Success Scenario

1. Member chooses to reserve a Title.
2. System verifies that no Copy of the Title is available and that the Member is eligible to reserve it.
3. System creates the Reservation, adds it to the end of the Title's queue, and displays the Member's position in the queue.

## Extensions

- **2a.** A Copy of the Title is Available:
  1. System tells the Member a Copy is available to borrow now (Borrow Item, UC2). No Reservation is created. Use case ends.
- **2b.** Member's account is suspended:
  1. System refuses the reservation and says the account is suspended. Use case ends.
- **2c.** Member already has a Waiting or Ready for Pickup Reservation for this Title:
  1. System refuses and shows the existing Reservation. Use case ends.
- **2d.** Member already has a Copy of this Title on loan:
  1. System refuses and says the Member already has this Title. Use case ends.

## Special Requirements

- The queue position shown is the Member's position among Waiting Reservations only.

## Frequency of Occurrence

- Occasional; less often than Borrow Item.

## Open Issues

- Is there a maximum number of active Reservations per Member ([O3](../decisions-and-assumptions.md#open-issues))?
- A Copy On Hold for someone else counts as not available, so 2a does not apply to it.
