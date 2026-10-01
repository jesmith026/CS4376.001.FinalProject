# UC9: Manage Catalog

| | |
|---|---|
| **Scope** | Library Management System |
| **Level** | User goal |
| **Primary Actor** | Librarian |
| **Detail** | Casual |

Like Manage Members, the create, read, update, and delete operations on the catalog are grouped into one use case. The catalog has two levels: a **Title** describes an item, and each **Copy** is one physical instance of that Title.

## Stakeholders and Interests

- **Librarian:** wants to add and maintain catalog entries quickly.
- **Member:** wants the catalog accurate so searches and availability are correct.
- **Library:** wants every Copy uniquely identified, and wants no Copy removed while it is on loan or on hold.

## Preconditions

- The Librarian is logged in (UC10) with the Librarian role.

## Scenario A: Add Title

1. Librarian enters the Title's descriptive information: title, author/creator, item type (book, audiobook, DVD, and so on), and other details such as publication year.
2. System verifies the Title is not already in the catalog.
3. System creates the Title and displays it.

**Extensions**
- **2a.** A matching Title already exists:
  1. System shows the existing Title. Librarian may add Copies to it instead (Scenario B) or cancel.

## Scenario B: Add Copy

1. Librarian finds a Title (Search Catalog, UC1) and chooses to add Copies.
2. Librarian enters how many Copies to add.
3. System creates each Copy with a unique copy ID, sets each to Available, and displays the new copy IDs.

**Extensions**
- **3a.** The Title has waiting Reservations:
  1. System places each new Copy On Hold for the earliest waiting Reservations, in queue order, and sets those Reservations to Ready for Pickup.

## Scenario C: Update Title

1. Librarian finds a Title and edits its descriptive information.
2. System validates and records the changes.

## Scenario D: Remove Copy

1. Librarian finds a Copy by copy ID and chooses to remove it (for example, it was lost or damaged).
2. System verifies the Copy is not On Loan or On Hold.
3. System removes the Copy from circulation. Its Loan history is kept.

**Extensions**
- **2a.** The Copy is On Loan or On Hold:
  1. System refuses and states the Copy's status.

## Scenario E: Remove Title

1. Librarian finds a Title and chooses to remove it.
2. System verifies the Title has no remaining Copies and no waiting Reservations.
3. System removes the Title from the catalog.

**Extensions**
- **2a.** The Title still has Copies or waiting Reservations:
  1. System refuses and explains what must be removed or cancelled first.

## Open Issues

- What happens to waiting Reservations if the last Copy of a Title is removed? Currently they keep waiting until a new Copy is added (Scenario B, 3a).
- Is "removing" a Copy a deletion, or a status change (Withdrawn) that keeps it in the records? Currently treated as a status change, since its Loan history is kept.
