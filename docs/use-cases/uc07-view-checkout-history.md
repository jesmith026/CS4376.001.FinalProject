# UC7: View Checkout History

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

1. Member asks to view their checkout history.
2. System displays the Member's closed Loans, most recent first, each with its Title, borrow date, return date, and whether it was returned late.

## Extensions

- **2a.** Member has no closed Loans:
  1. System reports that there is no history yet.

## Special Requirements

- A Member can see only their own history. A Librarian sees only their own history here; viewing other members' records is part of Manage Members (UC8).

## Open Issues

- How long is history kept? Currently assumed to be kept indefinitely.
