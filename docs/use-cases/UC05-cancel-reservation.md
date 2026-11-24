# Use Case 5: Cancel Reservation
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Member
**Supporting Actor:** Librarian
### Stakeholders and Interests
- **Member:** Wants to cancel reservations that are no longer needed without affecting other reservations or borrowing records.
- **Librarian:** Wants to assist members with cancellations and cancel reservations for administrative reasons when necessary.
- **Library:** Wants accurate reservation records, fair queue management, proper handling of released holds, and accountability for administrative cancellations.
### Preconditions
- The user is authenticated.
- The member has an existing reservation.
- The user is authorized to cancel the selected reservation.
### Success Guarantee
- The selected reservation is marked Canceled.
- The reservation is removed from the active reservation queue.
- The system records the cancellation timestamp, type, and responsible user.
- Administrative cancellation reasons are preserved when applicable.
- Any associated physical copy hold is released.
- The system initiates reassignment of a released copy to the next eligible reservation.
- The reservation's historical information is preserved.
### Minimal Guarantee
- An unconfirmed cancellation does not modify the reservation.
- A failed cancellation transaction does not partially update reservation or hold records.
- Previously inactive reservations retain their existing statuses and histories.
- Successful cancellations remain valid even if subsequent copy reassignment fails.
- The system provides appropriate feedback about the cancellation outcome.
## Main Success Scenario
1. The member accesses their reservations.
2. The system presents the member's outstanding reservations.
3. The member selects a reservation to cancel.
4. The system presents the selected reservation's information and cancellation option.
5. The member requests cancellation.
6. The system requests confirmation of the cancellation.
7. The member confirms the cancellation.
8. The system verifies that the reservation belongs to the member and remains eligible for cancellation.
9. The system identifies whether the reservation has an associated physical copy on hold.
10. The system atomically changes the reservation's status to Canceled and releases any associated hold.
11. The system removes the reservation from the active queue.
12. The system records the cancellation timestamp, cancellation type, and identifier of the user who performed the cancellation.
13. If a physical copy was released, the system initiates reassignment to the next eligible reservation.
14. The system confirms that the reservation was canceled.
15. The member may select another reservation to cancel or end the interaction.
## Extensions
### 1a. Librarian Cancels on Behalf of a Member
1. An authenticated librarian initiates reservation cancellation on behalf of a member.
2. The system requests the member's identifier.
3. The librarian identifies the member.
4. The system retrieves the member's outstanding reservations.
5. The librarian selects the reservation the member wishes to cancel.
6. The cancellation is classified as Member-requested.
7. The system records the librarian as the user performing the cancellation.
8. The use case continues at Step 4.
### 1b. Librarian Initiates Administrative Cancellation
1. An authenticated librarian initiates an administrative reservation cancellation.
2. The librarian identifies the member and reservation.
3. The system retrieves the reservation information.
4. The librarian requests administrative cancellation.
5. The system requires an administrative cancellation reason.
6. The librarian provides the reason.
7. The system validates that the reason has been provided.
8. The cancellation is classified as Administrative.
9. The use case continues at Step 6.
### 3a. No Outstanding Reservations
1. The system determines that the member has no outstanding reservations.
2. The system informs the user that no reservations are available for cancellation.
3. No records are modified.
4. The use case ends.
### 6a. User Abandons Cancellation
1. The user declines confirmation or abandons the cancellation request.
2. The system leaves the reservation and any associated hold unchanged.
3. No cancellation record is created.
4. The user may select another reservation or end the interaction.
### 8a. Reservation Is Already Inactive
1. The system determines that the reservation has already been Canceled, Expired, or Fulfilled.
2. The system informs the user that the reservation is no longer active.
3. The system preserves the existing reservation status and historical information.
4. No records are modified.
5. The use case ends.
### 8b. User Is Not Authorized to Cancel the Reservation
1. The system determines that the user is not authorized to cancel the selected reservation.
2. The system rejects the cancellation request.
3. The system displays a message explaining that the operation is not permitted.
4. The reservation and associated physical copy remain unchanged.
5. The use case ends.
### 8c. Reservation Is Temporarily Suspended
1. The system identifies the reservation as Temporarily Suspended.
2. The system determines that the reservation remains eligible for cancellation.
3. The system preserves the reservation's historical priority information.
4. The use case continues at Step 9.
### 10a. Cancellation Transaction Fails
1. The system encounters an error while canceling the reservation or releasing its associated hold.
2. The system rolls back all changes associated with the cancellation transaction.
3. The reservation retains its previous status.
4. Any associated physical copy remains on hold for its original reservation holder.
5. No incomplete cancellation history is recorded.
6. The system informs the user that the cancellation could not be completed.
7. The user may retry the cancellation or end the interaction.
### 13a. Released Copy Is Assigned to Another Reservation
1. The system evaluates outstanding reservations for the released copy's title in first-come, first-served order.
2. The system checks reservation holders' eligibility.
3. The system skips members with overdue items, unpaid charges, or suspended accounts.
4. Skipped reservations retain their original timestamps and priority.
5. The system notifies members whose reservations are skipped because of eligibility restrictions.
6. The system selects the first eligible reservation.
7. The system assigns the released copy to that reservation.
8. The system creates a new 72-hour hold.
9. The system sends the new reservation holder an email identifying the title and hold expiration.
10. The use case continues at Step 14.
### 13b. No Eligible Reservations Remain
1. The system evaluates the remaining reservation queue.
2. The system determines that no reservation holder is currently eligible to receive a hold.
3. The system makes the released copy available for general borrowing.
4. Temporarily suspended reservations remain outstanding with their original priorities.
5. The use case continues at Step 14.
### 13c. Copy Reassignment Fails
1. The system encounters an error while attempting to reassign the released copy.
2. The system prevents partial or inconsistent reassignment updates.
3. The successful cancellation and hold release remain valid.
4. The released copy remains unavailable for general borrowing until reservation processing can be completed successfully.
5. The system records or reports the reassignment failure as appropriate.
6. The system does not restore the canceled reservation or its original hold.
7. The use case continues at Step 14.
### 14a. Administrative Cancellation Notification
1. The system identifies the cancellation as Administrative.
2. The system sends an email to the affected member.
3. The email identifies the library title and explains the administrative cancellation reason.
4. Notification delivery does not change the reservation's cancellation status.
5. The use case continues at Step 15.
### 15a. User Cancels Another Reservation
1. The user requests to cancel another outstanding reservation.
2. The system presents the remaining outstanding reservations.
3. The user selects another reservation.
4. The use case resumes at Step 3.
## Special Requirements
### Cancellation Eligibility
- Members may cancel their own outstanding reservations.
- Librarians may cancel reservations on behalf of members.
- Librarians may independently cancel reservations for administrative reasons.
- Reservations with Waiting, On Hold, or Temporarily Suspended statuses may be canceled.
- Canceled, Expired, and Fulfilled reservations cannot be canceled again.
- Already inactive reservations remain unchanged when cancellation is requested.
- Temporary suspension does not prevent a member from canceling their reservation.
- Cancellation is permitted only before the reservation has been fulfilled through checkout.
### Cancellation Confirmation
- The system requires confirmation before processing a cancellation.
- Users may abandon cancellation before confirming.
- Abandoned cancellations do not modify reservation or circulation records.
- Successfully canceled reservations cannot be restored to their original queue positions.
### Librarian Authorization
- Librarians may process member-requested cancellations.
- Librarians may cancel active reservations for administrative reasons without a member request.
- Administrative cancellations require a reason.
- The system records the identifier of the librarian performing an administrative cancellation.
- A librarian processing a member's request is recorded as the performing user, while the cancellation remains classified as Member-requested.
### Cancellation History
- Canceled reservations are retained rather than deleted.
- The system preserves the reservation identifier, member identifier, and library title identifier.
- The original reservation creation timestamp is preserved.
- The final reservation status is recorded as Canceled.
- The cancellation timestamp is recorded.
- The cancellation type is recorded as Member-requested or Administrative.
- The identifier of the user performing the cancellation is recorded.
- Administrative cancellation reasons are preserved.
### Cancellation of Active Holds
- Canceling an On Hold reservation releases its associated physical copy.
- A released copy cannot remain assigned to the canceled reservation.
- The system initiates reassignment immediately after successful cancellation.
- Released copies are evaluated against outstanding reservations in first-come, first-served order.
- Temporarily ineligible reservations are skipped without losing their original priority.
- Members whose only restriction is the borrowing limit may receive a hold.
- Eligible reservations receive a new 72-hour hold.
- If no eligible reservations remain, the released copy becomes available for general borrowing.
### Reservation Reassignment
- Reassignment is processed separately from the cancellation transaction.
- A successful cancellation is not reversed if reassignment fails.
- A copy awaiting successful reassignment after a processing failure remains unavailable for general borrowing.
- Reassignment must not create multiple active holds for the same physical copy.
- Existing reservation priorities must be preserved.
### Cancellation Notifications
- Members receive email notifications for administrative cancellations.
- Administrative cancellation emails identify the affected library title and cancellation reason.
- Member-requested cancellations do not generate cancellation emails.
- The system provides immediate confirmation of successful member-requested cancellations.
- Cancellation records remain valid regardless of notification delivery.
- Reassigned reservation holders receive the established hold notification.
- Members skipped during reassignment receive the established eligibility notification.
### Individual Cancellation Processing
- Each cancellation operation applies to one reservation.
- Users may cancel additional reservations by repeating the process.
- Multiple reservations are not canceled as a single batch.
- Each cancellation is processed independently.
### Transaction Consistency
- Reservation cancellation and associated hold release must occur atomically.
- If cancellation or hold release fails, neither change is committed.
- Cancellation history must remain consistent with the reservation's final status.
- Reassignment is a separate transaction.
- Failed reassignment does not invalidate a successful cancellation.
- Invalid or unauthorized cancellation requests must not modify system records.
- Historical reservation records must remain accurate.
### User Feedback
- The system requests confirmation before cancellation.
- The system confirms successful cancellations.
- The system informs users when reservations are already inactive.
- The system displays specific messages for unauthorized cancellation attempts.
- The system informs users when cancellation transactions fail.
- Administrative cancellation reasons are communicated to affected members by email.
## Technology and Data Variations List
### 1a. Reservation Access
- Members access reservations through their own reservation lists.
- Librarians access reservations through the associated member's account.
### 3a. Reservation Selection
- Users identify the individual reservation they wish to cancel.
- Only one reservation is selected for each cancellation operation.
### 5a. Cancellation Type
- Member-requested cancellations may be initiated directly by members or performed by librarians on their behalf.
- Administrative cancellations are initiated independently by librarians and require a reason.
### 6a. Cancellation Confirmation
- The system presents a confirmation request before processing the cancellation.
- The user may confirm or abandon the request.
### 14a. Cancellation Confirmation
- The system presents the result of the cancellation through the application interface.
- Administrative cancellation notifications are delivered by email.
## Frequency of Occurrence
- Expected to occur periodically during normal library operations.
- Members may cancel reservations when they no longer need the requested titles.
- Librarians may process member-requested or administrative cancellations.
- The exact cancellation volume has not been established.
## Miscellaneous
- Reservation history is retained after cancellation.
- Viewing outstanding reservations is handled through the View Reservations use case.
- Reservation creation is handled through UC-04: Reserve Item.
- Physical checkout is handled through the Borrow Item use case.