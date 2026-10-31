# Use Case 2: Borrow Item

## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian

### Stakeholders and Interests
- **Librarian:** Wants to process borrowing transactions efficiently and accurately while ensuring library policies are enforced.
- **Member:** Wants to borrow eligible library items and receive accurate due dates.
- **Library:** Wants accurate borrowing records, appropriate enforcement of borrowing policies, and reliable tracking of physical copies.

### Preconditions
- The librarian is authenticated and authorized to process borrowing transactions.

### Success Guarantee
For each successfully completed checkout:
- A new loan record exists.
- The loan is associated with the correct member and physical copy.
- The checkout date and due date are recorded.
- The due date is calculated using the configured loan period for the item's type.
- The physical copy's circulation status is Borrowed.
- The member's active loan count reflects the new loan.
- If the copy was held for the member, the associated reservation is marked as Fulfilled and its hold is released.
- The system provides confirmation of the successful checkout.

### Minimal Guarantee
- Failed checkout transactions do not create incomplete loan records.
- The affected copy's circulation status remains unchanged when its checkout fails.
- Failed checkouts do not increase the member's active loan count.
- Existing reservations and holds are not modified by failed checkout transactions, except through independently applicable expiration rules.
- Previously completed loans remain valid.
- The system provides an appropriate error message.

## Main Success Scenario
1. The librarian starts a new checkout session.
2. The system requests identification of the borrowing member.
3. The librarian identifies the member.
4. The system retrieves the member's account, verifies borrowing eligibility, and displays the member's information.
5. The librarian identifies a physical copy to be borrowed.
6. The system validates the copy, determines the applicable loan period, and adds the copy to the proposed checkout list with its expected due date.
7. The librarian repeats Steps 5 and 6 for each additional copy.
8. The system presents the proposed checkout list.
9. The librarian reviews and confirms the checkout session.
10. The system reevaluates borrowing eligibility and copy availability, then processes each proposed loan independently.
11. For each successful checkout, the system records the loan, including the member, copy, checkout date, and due date, and updates the copy's circulation status to Borrowed.
12. The system presents a summary of successful and unsuccessful checkouts, including applicable due dates.
13. The librarian ends the checkout session.

## Extensions

### 3a. Member Not Found
1. The system cannot locate a member associated with the supplied identifier.
2. The system informs the librarian that the member was not found.
3. The librarian may provide another membership identifier.
4. If another identifier is provided, the use case resumes at Step 3.
5. Otherwise, the checkout session ends without creating any loans.

### 4a. Member Is Ineligible to Borrow
1. The system determines that the member does not satisfy one or more borrowing eligibility requirements, including:
   - The member's account is suspended.
   - The member has one or more overdue items.
   - The member has outstanding unpaid charges.
   - The member has reached the configured maximum borrowing limit.
2. The system rejects the borrowing request.
3. The system identifies the applicable restriction and informs the librarian.
4. No loan is created.
5. The librarian may end the checkout session.

### 5a. Physical Copy Not Found
1. The system cannot locate a copy associated with the supplied identifier.
2. The system informs the librarian that the copy was not found.
3. The copy is not added to the proposed checkout list.
4. The librarian may identify another copy.
5. The use case resumes at Step 5.

### 6a. Physical Copy Is Unavailable
1. The system determines that the copy cannot be borrowed because:
   - The copy is already borrowed.
   - The copy is lost.
   - The copy is damaged beyond repair.
   - The copy is otherwise unsuitable for circulation.
   - The copy is on hold for another member.
2. The system rejects the proposed checkout.
3. The system informs the librarian of the specific availability restriction.
4. The copy is not added to the proposed checkout list.
5. Existing loan, copy, and reservation records remain unchanged.
6. The librarian may continue identifying other copies at Step 5.

### 6b. Physical Copy Is on Hold for the Current Member
1. The system determines that the copy is on hold for the member being served.
2. The system identifies the associated reservation.
3. The system verifies that the reservation hold has not expired.
4. The system adds the copy to the proposed checkout list and displays the expected due date.
5. The use case resumes at Step 7.
6. Upon session confirmation, the system reevaluates the member's borrowing eligibility and the validity of the hold.
7. If checkout succeeds, the system creates the loan, marks the reservation as Fulfilled, releases the hold, and updates the copy's status to Borrowed.
These changes are completed as part of the same individual checkout transaction.

### 6c. Reservation Hold Has Expired
1. The system determines that the reservation hold has expired.
2. The system rejects checkout under the expired hold.
3. The system informs the librarian that the hold is no longer valid.
4. The system applies the established reservation expiration policy.
5. The librarian may continue identifying other copies at Step 5.

### 7a. Proposed Checkout Exceeds Borrowing Limit
1. The system determines that the proposed checkout list exceeds the member's remaining borrowing capacity.
2. The system identifies the number of additional copies the member may borrow.
3. The system informs the librarian that the proposed checkout exceeds the configured limit.
4. The librarian may remove proposed copies until the checkout list satisfies the borrowing limit.
5. The use case resumes at Step 8.

### 9a. Librarian Removes a Proposed Copy
1. The librarian identifies a copy to remove from the proposed checkout list.
2. The system removes the selected copy.
3. The system updates and displays the proposed checkout list.
4. No loan or copy records are modified.
5. The use case resumes at Step 9.

### 9b. Librarian Cancels the Checkout Session
1. The librarian cancels the checkout session before confirmation.
2. The system discards the proposed checkout list.
3. No loans are created.
4. No physical copy circulation statuses are modified.
5. The use case ends.

### 10a. Member Becomes Ineligible Before Checkout Completion
1. The system determines that the member no longer satisfies one or more borrowing eligibility requirements.
2. The system rejects the affected proposed checkout.
3. The system informs the librarian of the applicable restriction.
4. No loan is created for the rejected copy.
5. The affected copy's circulation status remains unchanged.
6. Previously completed loans remain valid.
7. The system continues processing other proposed checkouts when possible.
If the affected copy is on hold for the member, the reservation remains unfulfilled and the hold remains subject to its original expiration deadline.

### 10b. Copy Becomes Unavailable Before Checkout Completion
1. The system determines that a proposed copy is no longer available for borrowing.
2. The system rejects the affected checkout.
3. The system informs the librarian of the availability restriction.
4. No loan is created for the copy.
5. Previously completed loans remain valid.
6. The system continues processing other proposed checkouts when possible.

### 10c. Individual Checkout Transaction Fails
1. The system encounters an error while processing an individual checkout.
2. The system prevents partial or inconsistent changes associated with the failed loan.
3. No loan is committed for the affected copy.
4. The system preserves the copy's previous circulation status.
5. Previously completed checkout transactions remain valid.
6. The system reports the failed checkout and its reason.
7. The system continues processing other proposed checkouts when possible.
8. The use case resumes at Step 12 after processing the remaining proposed checkouts.

## Special Requirements

### Borrowing Limits
- The system shall enforce the currently configured maximum number of active loans.
- The default borrowing limit is five items.
- Each successful checkout counts toward the member's active loan total.
- Reservations do not count toward the borrowing limit until checkout.
- The system shall prevent the number of active loans from exceeding the configured limit.

### Loan Periods
- Books have a default loan period of 21 calendar days.
- Audiobooks have a default loan period of 14 calendar days.
- DVDs have a default loan period of 7 calendar days.
- Loan periods are configurable by authorized librarians.
- Due dates are calculated using the applicable configured loan period at checkout.
- Changes to loan periods do not modify due dates of existing loans.

### Reservation Holds
- A held copy may be borrowed only by the member for whom it is reserved.
- Reservation holds expire after 72 hours.
- A reservation does not override borrowing eligibility requirements.
- The loan period begins when checkout is successfully completed.
- Successful checkout of a held copy fulfills the associated reservation.

### Transaction Consistency
- Each individual loan is processed as an independent transaction.
- All changes associated with one loan must complete consistently.
- Failure of one checkout must not invalidate previously completed loans.
- Invalid borrowing requests must not modify loan or copy records.
- No loans are created until the librarian confirms the checkout session.

### User Feedback
- The system shall provide specific error messages when checkout requests fail.
- The system shall confirm successful checkouts.
- The system shall display due dates for completed loans.
- The system shall provide a summary identifying successful and unsuccessful checkouts.

## Technology and Data Variations List

### 3a. Member Identification
- The librarian may identify the member by scanning a membership identifier.
- Alternatively, the librarian may enter the membership identifier manually.

### 5a. Physical Copy Identification
- The librarian may identify a physical copy using a barcode scanner.
- Alternatively, the librarian may enter the copy's unique identifier manually.

## Frequency of Occurrence
Expected to occur frequently during normal library operations..

