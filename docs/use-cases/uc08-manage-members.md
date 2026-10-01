# UC8: Manage Members

| | |
|---|---|
| **Scope** | Library Management System |
| **Level** | User goal |
| **Primary Actor** | Librarian |
| **Detail** | Casual |

Following Larman's guidance, the create, read, update, and delete operations on members are grouped into one use case. Each operation is written as its own short scenario.

## Stakeholders and Interests

- **Librarian:** wants to onboard and maintain members quickly and accurately.
- **Member:** wants their information correct and private.
- **Library:** wants no duplicate members and no accounts closed while items are still out.

## Preconditions

- The Librarian is logged in (UC10) with the Librarian role.

## Scenario A: Register Member

1. Librarian enters the new member's name and contact information (email and phone).
2. System verifies that no existing member has the same email.
3. System creates the Member with a unique member ID, sets the account to Active, creates login credentials, and displays the new member ID.

**Extensions**
- **2a.** A member with that email already exists:
  1. System shows the existing member. Librarian may update that member instead (Scenario B) or cancel.
- **3a.** The new person is a librarian:
  1. Librarian also grants the Librarian role.

## Scenario B: View or Update Member

1. Librarian finds a member by member ID, name, or email.
2. System displays the member's information, account status, open Loans, and Reservations.
3. Librarian edits the member's name or contact information and saves.
4. System validates and records the changes.

**Extensions**
- **1a.** No member matches:
  1. System reports no match. Librarian searches again.
- **4a.** The new email belongs to another member:
  1. System rejects the change and explains why.

## Scenario C: Suspend or Reactivate Member

1. Librarian finds the member (Scenario B, steps 1 and 2).
2. Librarian suspends an Active account, or reactivates a Suspended one.
3. System records the new status.

A suspended Member cannot borrow (UC2) or reserve (UC4) but can still return items (UC3) and view their account (UC6, UC7).

## Scenario D: Close Member Account

1. Librarian finds the member (Scenario B, steps 1 and 2) and chooses to close the account.
2. System verifies the member has no open Loans.
3. System cancels the member's active Reservations (passing any held Copies along as in UC5, extension 4a) and marks the account Closed. Loan history is kept.

**Extensions**
- **2a.** The member has open Loans:
  1. System refuses and lists the items still out.

## Open Issues

- If member types are adopted ([O1](../decisions-and-assumptions.md#open-issues)), Scenario A also records the member type, and Scenario B can change it.
- Can a Librarian remove the Librarian role from another Librarian, or from themselves?
