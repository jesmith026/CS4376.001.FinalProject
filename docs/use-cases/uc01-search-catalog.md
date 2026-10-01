# UC1: Search Catalog

| | |
|---|---|
| **Scope** | Library Management System |
| **Level** | User goal |
| **Primary Actor** | Member |
| **Detail** | Casual |

## Stakeholders and Interests

- **Member:** wants to find a title quickly and see whether a copy is available.
- **Library:** wants members to see accurate availability so they borrow or reserve correctly, without exposing who has a copy on loan.

## Preconditions

- The Member is logged in (UC10).

## Success Guarantee (Postconditions)

- None. This use case does not change system state.

## Main Success Scenario

1. Member enters search criteria: any combination of title, author/creator, and item type. Leaving all criteria blank browses the whole catalog.
2. System displays the matching Titles, each with its author/creator, item type, and number of available Copies.
3. Member selects a Title.
4. System displays the Title's details and the status of each Copy (Available, On Loan with due date, or On Hold).

## Extensions

- **2a.** No Titles match the criteria:
  1. System reports that nothing matched. Member may enter new criteria (return to step 1).
- **4a.** Member wants a Title with an available Copy:
  1. Member borrows it with Borrow Item (UC2).
- **4b.** Member wants a Title with no available Copy:
  1. Member reserves it with Reserve Item (UC4).

## Special Requirements

- Search results never show which Member has a Copy on loan or on hold.
