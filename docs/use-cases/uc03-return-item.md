# Use Case 3: Return Item
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
### Stakeholders and Interests
- **Librarian:** Wants to accurately process returned items, assess damage, and maintain correct circulation records.
- **Member:** Wants returned items credited to their account and any applicable charges calculated accurately.
- **Library:** Wants reliable borrowing histories, accurate financial records, and proper handling of physical copies and reservations.
### Preconditions
- The librarian is authenticated and authorized to process returns.
### Success Guarantee
- Each successfully processed return is recorded with its effective return date and actual processing timestamp.
- The associated loan is completed.
- Applicable overdue fines or replacement charges are determined.
- The physical copy's circulation status is updated.
- Outstanding reservations are processed when appropriate.
- Borrowing and financial histories are preserved.
### Minimal Guarantee
- An unsuccessful return does not alter its associated loan, copy, financial, or reservation records.
- Previously completed returns within the same session remain valid.
- The system identifies unsuccessful returns and provides an explanation.
## Main Success Scenario
1. The librarian initiates a return session.
2. The system requests a physical copy identifier.
3. The librarian identifies a physical copy being returned.
4. The system identifies the copy and its associated active loan.
5. The system presents the borrower, checkout date, and due date.
6. The librarian assesses whether the copy shows signs of damage.
7. The system adds the copy to the proposed return list, using the identification timestamp as its default effective return date.
8. The librarian repeats Steps 3 through 7 for additional copies as needed.
9. The system presents the proposed return list.
10. The librarian reviews the proposed returns and makes any necessary corrections.
11. The librarian confirms the return session.
12. The system independently validates and processes each proposed return.
13. For each successful return, the system records the effective return date and actual processing timestamp.
14. The system completes the associated loan.
15. The system determines any applicable overdue fine using the effective return date, item type, and current replacement cost.
16. The system updates the physical copy's circulation status based on its assessed condition.
17. The system processes outstanding reservations when applicable.
18. The system confirms the completed return and presents any applicable charges.
19. The system repeats Steps 12 through 18 for the remaining proposed returns.
20. The system presents a summary of successful and unsuccessful returns.
21. The librarian ends the return session.
## Extensions
### 4a. Invalid Return
1. The system determines that the physical copy identifier does not exist or that the copy has no active loan and is not eligible for lost-item recovery.
2. The system rejects the affected return and explains the reason.
3. No records are modified for the rejected return.
4. If the error occurs before confirmation, the librarian may identify another copy.
5. If the error occurs during processing, previously completed returns remain valid.
6. The librarian may continue with other returns or end the session.
### 4b. Previously Lost Item
1. The system identifies the copy as previously declared lost.
2. The system retrieves the original loan and associated replacement charge.
3. The system determines whether the replacement charge has been fully paid.
#### 4b1. Replacement Charge Not Fully Paid
1. The system permits the return to proceed.
2. The librarian assesses the recovered item's physical condition.
3. The system adds the copy to the proposed return list.
4. Upon confirmation, the system records the effective return date and actual processing timestamp.
5. The system waives the outstanding replacement charge.
6. The system calculates the applicable overdue fine using the original due date and effective return date.
7. The system applies the item's daily fine rate and the current replacement-cost cap.
8. The system updates the copy's condition and circulation status.
9. The system preserves the original borrowing and financial records.
10. The system confirms the return and presents any applicable overdue fine.
#### 4b2. Replacement Charge Fully Paid
1. The system rejects the return.
2. The system informs the librarian that payment of the replacement charge transferred ownership to the member.
3. No return transaction is created.
4. The original borrowing and payment records remain unchanged.
5. The copy remains retired from library circulation.
6. The librarian may continue processing other copies.
### 6a. Damage Suspected
1. The librarian examines the physical copy.
2. The librarian determines whether the damage is minor or beyond repair.
3. The librarian records the assessed condition.
4. The system applies the corresponding damage policy.
#### 6a1. Minor Damage
1. The librarian determines whether the copy remains suitable for circulation.
2. The system records the assessed condition and circulation decision.
3. No damage-related replacement charge is generated.
4. The return proceeds normally.
5. If the copy is suitable, it may become available or fulfill an outstanding reservation.
6. If the copy is unsuitable, it remains unavailable until a librarian approves it for circulation.
#### 6a2. Damage Beyond Repair
1. The librarian identifies the copy as damaged beyond repair.
2. The system determines the title's current replacement cost.
3. The system generates a replacement charge equal to that cost.
4. The replacement charge takes the place of the overdue fine for the same loan.
5. The system completes the return transaction.
6. The system records the copy as damaged beyond repair and permanently removes it from circulation.
7. The system preserves borrowing, damage, and financial records.
8. The system confirms the return and presents the replacement charge.
### 10a. Librarian Modifies the Effective Return Date
1. The librarian selects a proposed return.
2. The librarian specifies a different effective return date.
3. The system validates the supplied date.
4. The system updates the proposed return if the date is valid.
5. The system recalculates the applicable overdue fine using the revised date.
6. The system presents the updated return information.
7. The librarian continues reviewing the proposed returns at Step 10.
### 10b. Invalid Effective Return Date
1. The system determines that the effective return date precedes checkout or falls after the actual processing date.
2. The system rejects the invalid date and explains the reason.
3. No loan or copy records are modified.
4. The librarian may provide another date or remove the proposed return.
5. The use case resumes at Step 10.
### 10c. Librarian Removes a Proposed Return
1. The librarian identifies a copy to remove from the proposed return list.
2. The system removes the proposed return.
3. The system presents the updated list.
4. No loan or copy records are modified.
5. The librarian continues reviewing the proposed returns at Step 10.
### 11a. Librarian Cancels the Return Session
1. The librarian cancels the session before confirmation.
2. The system discards all proposed returns.
3. No proposed loans are completed.
4. No physical copy statuses or financial records are modified as a result of the canceled session.
5. The use case ends.
### 12a. Individual Return Transaction Fails
1. The system encounters an error while processing an individual return.
2. The system prevents partial or inconsistent updates for the affected return.
3. The affected loan, copy, financial records, and reservation records remain unchanged by the failed transaction.
4. Previously completed returns remain valid.
5. The system continues processing other proposed returns when possible.
6. The system includes the failed return and its reason in the session summary.
## Special Requirements
### Return Date Determination
- The default effective return date is the timestamp when the librarian identifies the physical copy.
- The librarian may specify an earlier effective return date, including for after-hours returns.
- The effective return date cannot precede the original checkout date or exceed the actual processing date.
- No additional limit applies to how far back a valid return date may be adjusted.
- Members cannot modify return dates.
- Effective return dates and actual processing timestamps are recorded separately.
- Overdue calculations use the effective return date.
### Multiple-Item Return Sessions
- A librarian may process multiple copies in one return session.
- The librarian must confirm the session before any proposed returns are committed.
- Each return is processed as an independent transaction.
- Failure of one return does not invalidate previously completed returns.
- Proposed returns may be removed before confirmation.
### Overdue Fine Calculation
- Overdue fine totals are calculated dynamically rather than stored as independently maintained totals.
- Books incur $0.25 per overdue day.
- Audiobooks incur $0.10 per overdue day.
- DVDs incur $0.50 per overdue day.
- Overdue fines begin accumulating the day after the due date.
- The effective return date determines overdue days for returned items.
- An overdue fine cannot exceed the title's current replacement cost.
- Changes to replacement costs affect subsequent calculations.
- Completed payment records are preserved.
### Damage Assessment
- Detailed inspections are performed when the librarian suspects damage.
- Minor damage does not generate a replacement charge.
- The librarian determines whether a copy with minor damage remains suitable for circulation.
- Copies deemed unsuitable remain unavailable until approved for circulation.
- Damage beyond repair generates a replacement charge equal to the current replacement cost.
- The replacement charge replaces the overdue fine for the same irreparably damaged item.
- Irreparably damaged copies are permanently removed from circulation.
### Previously Lost Items
- Previously lost copies may be accepted as returns only if their replacement charges have not been fully paid.
- Accepting a previously lost copy waives its outstanding replacement charge.
- The applicable overdue fine is calculated using the original due date and effective return date.
- Recovered copies must be assessed for damage before returning to circulation.
- Copies whose replacement charges have been fully paid are considered member-owned and cannot be returned to the library.
### Reservation Processing
- Returned copies suitable for circulation are evaluated against outstanding reservations.
- Reservations follow first-come, first-served ordering based on their original timestamps.
- Temporarily ineligible reservation holders are skipped when assigning holds.
- Members whose only borrowing restriction is their loan limit may still receive a hold.
- Members with overdue items, unpaid charges, or suspended accounts cannot receive holds.
- Skipped reservations retain their original timestamps and priority for future availability.
- Eligible reservation holders receive a 72-hour hold.
- The system sends the appropriate notification when a hold is created.
- If no eligible reservations remain, the copy becomes available for general borrowing.
### Transaction Consistency
- Each individual return is processed atomically.
- Loan, copy, financial, and reservation updates associated with a return must remain consistent.
- Invalid returns cannot alter system records.
- Failure of one return does not invalidate previously completed returns.
### User Feedback
- The system provides specific error messages when returns fail.
- Successful returns are confirmed.
- Applicable overdue fines and replacement charges are displayed.
- The system provides a session summary identifying successful and unsuccessful returns.
## Technology and Data Variations List
### 3a. Physical Copy Identification
- The librarian may scan the copy's identifier or enter it manually.
### 10a. Effective Return Date Entry
- The librarian may retain the default return date or specify another valid date.
### 20a. Session Summary
- The system presents successful returns, unsuccessful returns, and applicable charges.
## Frequency of Occurrence
- Expected to occur frequently during normal library operations.
- The exact transaction volume has not been established.
## Miscellaneous
- The return process supports normal returns, previously lost item recovery, and damage assessment.
- Return-date adjustments support situations such as after-hours book drops.