# Use Cases

Use cases for the Library Management System, written in the style of Larman, *Applying UML and Patterns* (3rd ed.). Each use case is named for an actor's goal and written at the **user-goal level**, except Log In, which is a subfunction.

## Actors

| Actor | Description |
|---|---|
| **Member** | A registered library member who searches, borrows, returns, and reserves items on their own (self-service). |
| **Librarian** | A Member with additional permissions to manage the catalog and member accounts. Librarian is a specialization of Member (actor generalization), so a Librarian can perform every Member use case. |

There is no guest or public actor. Every use case requires a logged-in Member or Librarian.

## Use Case Index

| UC | Use Case | Primary Actor | Level | Detail | Assignment Reqs |
|---|---|---|---|---|---|
| [UC1](uc01-search-catalog.md) | Search Catalog | Member | User goal | Casual | 4 |
| [UC2](uc02-borrow-item.md) | Borrow Item | Member | User goal | Fully dressed | 8, 9, 10, 11 |
| [UC3](uc03-return-item.md) | Return Item | Member | User goal | Fully dressed | 12, 13, 14, 17 |
| [UC4](uc04-reserve-item.md) | Reserve Item | Member | User goal | Fully dressed | 15, 16 |
| [UC5](uc05-cancel-reservation.md) | Cancel Reservation | Member | User goal | Casual | 16, 17 |
| [UC6](uc06-view-my-account.md) | View My Account | Member | User goal | Casual | 6, 7, 14 |
| [UC7](uc07-view-checkout-history.md) | View Checkout History | Member | User goal | Casual | 7 |
| [UC8](uc08-manage-members.md) | Manage Members | Librarian | User goal | Casual | 5 |
| [UC9](uc09-manage-catalog.md) | Manage Catalog | Librarian | User goal | Casual | 1, 2, 3 |
| [UC10](uc10-log-in.md) | Log In | Member | Subfunction | Brief | (assumption) |

UC2, UC3, and UC4 are the candidates for the partial implementation.

## Key Terms

These will move to the Glossary once we start it.

| Term | Meaning |
|---|---|
| **Title** | A catalog entry describing an item: title, author/creator, item type (book, audiobook, DVD, and so on). One Title can have many Copies. |
| **Copy** | One physical instance of a Title, with its own unique copy ID. This is what a Member actually borrows. |
| **Loan** | The record of one Copy borrowed by one Member, with a borrow date, due date, and (once returned) a return date. |
| **Overdue** | A Loan that is still open after its due date. Derived from the dates, not stored. |
| **Reservation** | A Member's request for a Title (not a specific Copy) when no Copy is available. Reservations for a Title are queued first come, first served. |
| **Hold** | A returned Copy set aside for the Member whose Reservation is first in the queue. The Reservation's status becomes Ready for Pickup. |

## Decisions, Assumptions, and Open Issues

All decisions, assumptions, and open questions that go beyond the assignment text are tracked in [`../decisions-and-assumptions.md`](../decisions-and-assumptions.md). Use cases refer to them by ID (for example D30 or O1).
