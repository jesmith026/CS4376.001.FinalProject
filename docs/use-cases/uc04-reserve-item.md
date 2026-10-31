# UC-04: Reserve Item
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Member
**Supporting Actor:** Librarian
### Stakeholders and Interests
- **Member:** Wants to reserve unavailable library titles and maintain a fair position in the reservation queue.
- **Librarian:** Wants to assist members with reservations and ensure reservation policies are followed.
- **Library:** Wants fair reservation allocation, accurate availability information, and consistent reservation records.
### Preconditions
- The member is authenticated.
- The member has selected a library title from the catalog.
### Success Guarantee
- A reservation is created for the correct member and library title.
- The reservation's creation timestamp is recorded.
- The reservation is assigned a Waiting status and included in the appropriate first-come, first-served queue.
- The system confirms the reservation and displays its timestamp and current queue position.
### Minimal Guarantee
- An unsuccessful reservation request does not create an incomplete reservation.
- Existing reservations, timestamps, priorities, and queue information remain unchanged.
- The system explains why the reservation could not be completed.
## Main Success Scenario
1. The member selects an unavailable library title from the catalog.
2. The system presents the title's information and the option to reserve it.
3. The member requests a reservation for the selected title.
4. The system verifies that the member's account is active and not suspended.
5. The system verifies that the member does not already have an outstanding reservation for the title.
6. The system verifies that the title remains in the active catalog and that all its physical copies are unavailable.
7. The system creates a reservation associated with the member and selected title.
8. The system records the reservation's creation timestamp and assigns it a Waiting status.
9. The system adds the reservation to the title's first-come, first-served reservation queue.
10. The system determines the reservation's current queue position.
11. The system confirms the reservation and presents the title, creation timestamp, and queue position.
## Extensions
### 4a. Invalid Reservation
1. The system determines that the reservation is invalid for one or more of the following reasons:
   - The member's account is suspended.
   - The member already has an outstanding reservation for the title.
   - The title no longer exists in the active catalog.
   - At least one physical copy is available for general borrowing.
2. The system rejects the reservation request.
3. The system explains the specific reason for rejection.
4. No new reservation is created.
5. Existing reservations and their queue priorities remain unchanged.
6. The use case ends.
### 7a. Reservation Creation Fails
1. The system encounters an error while creating or recording the reservation.
2. The system prevents partial or inconsistent reservation updates.
3. No incomplete reservation record remains.
4. The existing reservation queue remains unchanged.
5. The system reports that the reservation could not be completed.
6. The use case ends.
### 1a. Librarian Places a Reservation on Behalf of a Member
1. An authenticated librarian initiates a reservation on behalf of a registered member.
2. The system requests the member's identifier.
3. The librarian identifies the member.
4. The system retrieves the member's account.
5. The librarian identifies the unavailable library title the member wishes to reserve.
6. The system validates the member's reservation eligibility, existing reservations, and title availability.
7. If validation succeeds, the system creates a reservation associated with the identified member.
8. The system records the creation timestamp and includes the reservation in the appropriate queue.
9. The system confirms the reservation and presents the member's queue position.
10. The reservation belongs to the member, not the librarian who initiated it.
## Special Requirements
### Reservation Eligibility
- Members must have active, unsuspended accounts to create reservations.
- Members with overdue items may create reservations.
- Members with outstanding unpaid charges may create reservations.
- Members who have reached the configured borrowing limit may create reservations.
- Suspended members cannot create new reservations.
- Reservation eligibility is evaluated when a reservation is requested.
- Borrowing eligibility is evaluated again when a physical copy becomes available and at checkout.
### Duplicate Reservations
- A member may have only one outstanding reservation for a particular library title.
- Additional reservation requests for the same title are rejected.
- Rejected duplicate requests do not change the existing reservation's priority.
- Members may create another reservation after an earlier reservation is fulfilled, canceled, or expired, subject to reservation eligibility requirements.
### Reservation Availability
- Reservations are permitted only when all physical copies of a title are unavailable.
- The system verifies current availability when the reservation is requested.
- Availability information from an earlier catalog search is not authoritative.
- Borrowed copies and copies held for other members are considered unavailable.
- If a copy becomes available for general borrowing before the reservation is processed, the system rejects the request.
- Reservations are associated with library titles rather than individual physical copies.
### Reservation Priority
- Reservations follow a first-come, first-served policy.
- Priority is determined by each reservation's original creation timestamp.
- Earlier reservations have priority over later reservations.
- Temporarily suspended reservations retain their original timestamps and priority.
- Queue positions include all outstanding reservations, including temporarily suspended reservations.
- Queue positions change when earlier reservations are fulfilled, canceled, or expired.
- Members may view their current queue positions through the View Reservations use case.
### Reservation Eligibility Changes
- Existing reservations are not automatically canceled when members develop temporary borrowing restrictions.
- Members with overdue items, unpaid charges, or suspended accounts cannot receive holds while those restrictions remain.
- Such reservations are temporarily suspended.
- Temporarily suspended reservations retain their original timestamps and priority.
- Once the applicable restrictions are resolved, the reservation becomes eligible for fulfillment again.
- Restoring eligibility does not interrupt an active hold assigned to another member.
- Members whose only borrowing restriction is reaching the borrowing limit may still receive a hold.
### Reservation Fulfillment
- When a physical copy becomes available, the system evaluates outstanding reservations in priority order.
- The system evaluates each reservation holder's eligibility to receive a hold.
- Members with overdue items, unpaid charges, or suspended accounts are skipped.
- Skipped reservations are temporarily suspended rather than canceled.
- The system notifies members whose reservations are skipped because of eligibility restrictions.
- The first eligible reservation receives the available copy.
- Members whose only restriction is the borrowing limit remain eligible to receive holds.
- If no eligible reservations remain, the copy becomes available for general borrowing while temporarily suspended reservations remain outstanding.
### Reservation Holds
- When a copy is assigned to a reservation, the system places that copy on hold for the member.
- Holds last 72 hours from their creation timestamps.
- Other members cannot borrow a held copy.
- The member must complete checkout before the hold expires.
- The loan period begins only after checkout is successfully completed.
- When a hold expires, the system releases the copy.
- The released copy is offered to the next eligible reservation.
- If no eligible reservations remain, the copy becomes available for general borrowing.
### Reservation Notifications
- The system sends an email when a copy becomes available and is placed on hold for a member.
- Hold notifications identify the reserved title and the hold expiration date and time.
- The system notifies members when their reservations are skipped because of eligibility restrictions.
- Notifications are sent to the email address associated with the member's account.
- No additional reminder is required before a hold expires.
- Sending notifications does not change reservation priority or hold expiration times.
### Reservation Confirmation
- The system creates a reservation immediately after successful validation.
- No additional confirmation step is required.
- The confirmation identifies the title, reservation timestamp, and current queue position.
- The system does not calculate estimated availability dates.
### Transaction Consistency
- Reservation creation is performed as a consistent transaction.
- Each successful reservation is associated with the correct member and title.
- Each successful reservation has a valid creation timestamp and an appropriate queue position.
- Invalid reservation requests do not modify existing reservation records.
- Failed creation attempts do not leave incomplete reservations or inconsistent queue information.
### User Feedback
- The system confirms successfully created reservations.
- The system displays specific error messages when reservation requests fail.
- Reservation confirmations include the reserved title and current queue position.
- Members are informed when a title becomes available for general borrowing before their reservation is submitted.
## Technology and Data Variations List
### 1a. Catalog Selection
- The member may locate the title through catalog search results or the title's detailed information.
### 3a. Reservation Initiation
- The member initiates the reservation directly from the selected title's catalog information.
### 4a. Member Identification
- For member-initiated reservations, the system identifies the member through the authenticated session.
- For librarian-initiated reservations, the librarian may scan or manually enter the member's identifier.
### 11a. Reservation Confirmation
- The system presents the reservation confirmation through the application interface.
## Frequency of Occurrence
- Expected to occur regularly during normal library operations.
- The exact reservation volume has not been established.
## Miscellaneous
- Reservation creation and reservation fulfillment are separate processes.
- Creating a reservation does not guarantee that the member will be eligible to borrow the item when it becomes available.
- A reservation does not automatically create a loan.
- Physical checkout is completed by a librarian through the Borrow Item use case.