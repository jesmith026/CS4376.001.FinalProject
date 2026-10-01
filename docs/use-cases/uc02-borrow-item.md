# UC2: Borrow Item

| | |
|---|---|
| **Scope** | Library Management System |
| **Level** | User goal |
| **Primary Actor** | Member |
| **Detail** | Fully dressed |

## Stakeholders and Interests

- **Member:** wants to check out items quickly and know exactly when each is due.
- **Library:** wants an accurate record of which Member has which Copy, and wants borrowing rules enforced (loan limit, no borrowing while suspended or overdue).
- **Members with Reservations:** want a Copy held for them never to be lent to someone else.

## Preconditions

- The Member is logged in (UC10).

## Success Guarantee (Postconditions)

- A Loan was created for each borrowed Copy and associated with the Member and the Copy.
- Each Loan's borrow date was set to today and its due date was set to today plus the loan period.
- Each borrowed Copy's status became On Loan.
- If a borrowed Copy was on hold for this Member, the matching Reservation was marked Fulfilled and removed from the Title's queue.

## Main Success Scenario

1. Member starts a checkout.
2. System verifies the Member is eligible to borrow.
3. Member enters the copy ID of an item to borrow.
4. System verifies the Copy can be lent to this Member, and displays its Title and the due date it will have.

   *Member repeats steps 3 and 4 until done.*

5. Member confirms the checkout.
6. System records a Loan for each Copy, marks each Copy On Loan, and displays a receipt listing each Title and its due date.

## Extensions

- **\*a.** At any time before step 5, Member cancels the checkout:
  1. System discards the pending items. No Loans are recorded.
- **2a.** Member's account is suspended:
  1. System refuses the checkout and says the account is suspended. Use case ends.
- **2b.** Member has one or more overdue Loans:
  1. System refuses the checkout and lists the overdue items. Use case ends.
- **2c.** Member is already at their loan limit:
  1. System refuses the checkout and states the limit. Use case ends.
- **3a.** Copy ID is not found:
  1. System reports the invalid ID. Member re-enters it (return to step 3).
- **4a.** Copy is already On Loan:
  1. System refuses the Copy and offers to reserve the Title (Reserve Item, UC4).
- **4b.** Copy is On Hold for a different Member:
  1. System refuses the Copy, says it is held for another member, and offers to reserve the Title (UC4).
- **4c.** Copy is On Hold for this Member:
  1. System notes the Copy will fulfill the Member's Reservation. Continue at step 4.
- **4d.** Adding this Copy would put the Member over their loan limit:
  1. System refuses the Copy and states the limit. Member may confirm the Copies already entered (step 5) or cancel.
- **4e.** Member has already entered this Copy in the current checkout:
  1. System ignores the duplicate entry.

## Special Requirements

- Every refusal states its reason in plain language.
- The receipt shows each due date clearly.

## Frequency of Occurrence

- Continuous. This is the most frequent use case.

## Open Issues

- Loan period and loan limit values, and whether they depend on member type ([O1, O2](../decisions-and-assumptions.md#open-issues)).
- Confirm that any overdue Loan blocks borrowing (2b, [D23](../decisions-and-assumptions.md#borrowing-and-returning)).
