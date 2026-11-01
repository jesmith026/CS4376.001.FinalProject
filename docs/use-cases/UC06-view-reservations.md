# Use Case 6: View Reservations
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Member
**Supporting Actor:** Librarian
### Stakeholders and Interests
- **Member:** Wants to view current reservations, monitor queue positions, check hold expiration times, and review reservation history.
- **Librarian:** Wants to view a selected member's reservations to assist with questions and reservation management.
- **Library:** Wants members and librarians to access accurate reservation information while protecting member privacy and preserving reservation records.
### Preconditions
- The user is authenticated.
- The user is authorized to access the requested member's reservation information.
### Success Guarantee
- The system retrieves and presents the member's current reservation information.
- Active reservations and reservation history are displayed separately.
- Applicable queue positions and hold expiration times are presented.
- Reservations are ordered according to the established display rules.
- No reservation, loan, circulation, or financial records are modified.
### Minimal Guarantee
- Reservation retrieval failures do not modify system records.
- The system informs the user when reservation information cannot be retrieved.
- The user may retry an unsuccessful retrieval operation.
- Potentially outdated reservation information is not presented as current.
## Main Success Scenario
1. The member requests to view their reservations.
2. The system identifies the member through the authenticated session.
3. The system retrieves the member's active reservations and reservation history.
4. The system determines the current status of each reservation.
5. For each Waiting reservation, the system determines its current queue position using all outstanding reservations for the associated title.
6. For each On Hold reservation, the system retrieves the hold expiration date and time.
7. The system organizes Waiting, On Hold, and Temporarily Suspended reservations into the Active Reservations section.
8. The system organizes Canceled, Expired, and Fulfilled reservations into the Reservation History section.
9. The system sorts active reservations by their original creation timestamps, oldest first.
10. The system sorts historical reservations by the dates they became inactive, newest first.
11. The system presents both sections, displaying each reservation's library title, creation date, and current status, along with applicable queue positions and hold expiration times.
12. The member reviews their reservation information.
13. The member may request updated reservation information.
14. The system retrieves and presents the current reservation information.
15. The member ends the interaction.
## Extensions
### 1a. Librarian Views a Member's Reservations
1. An authenticated librarian requests to view a member's reservations.
2. The system requests the member's identifier.
3. The librarian identifies the member.
4. The system retrieves the corresponding member account.
5. The system verifies the librarian's authorization to view the member's reservations.
6. The use case continues at Step 3 using the identified member's account.
### 3a. Member Has No Reservations
1. The system determines that the member has no active or historical reservations.
2. The system presents the Active Reservations section with the message "No active reservations."
3. The system presents the Reservation History section with the message "No reservation history."
4. The member may request updated information or end the interaction.
5. The use case resumes at Step 13.
### 7a. Member Has No Active Reservations
1. The system determines that the member has no Waiting, On Hold, or Temporarily Suspended reservations.
2. The system presents the Active Reservations section with the message "No active reservations."
3. The system continues to present any available reservation history.
4. The use case continues at Step 12.
### 8a. Member Has No Reservation History
1. The system determines that the member has no Canceled, Expired, or Fulfilled reservations.
2. The system presents the Reservation History section with the message "No reservation history."
3. The system continues to present any active reservations.
4. The use case continues at Step 12.
### 4a. Reservation Is Temporarily Suspended
1. The system identifies a reservation with a Temporarily Suspended status.
2. The system includes the reservation in the Active Reservations section.
3. The system displays the reservation's title, creation date, and Temporarily Suspended status.
4. The system does not display the temporary suspension reason or the reservation's queue position.
5. The reservation retains its original priority and remains included when calculating queue positions for other reservations.
6. The use case continues at Step 5.
### 6a. Reservation Has an Active Hold
1. The system identifies a reservation with an On Hold status.
2. The system retrieves the associated hold expiration date and time.
3. The system includes the reservation in the Active Reservations section.
4. The system displays the hold expiration information alongside the reservation's basic information.
5. The use case continues at Step 7.
### 13a. Member Does Not Request a Refresh
1. The member reviews the displayed reservation information without requesting an update.
2. The system does not automatically refresh the information.
3. The member may continue reviewing the reservations or end the interaction.
4. The use case continues at Step 15.
### 14a. Reservation Information Has Changed
1. The system retrieves updated reservation information.
2. The system identifies changes in reservation statuses, queue positions, or hold expiration information.
3. The system reorganizes the Active Reservations and Reservation History sections.
4. The system recalculates applicable queue positions and applies the established sorting rules.
5. The system presents the updated information.
6. The use case continues at Step 15.
### 3b. Reservation Retrieval Fails
1. The system encounters an error while retrieving reservation information.
2. The system informs the user that the reservation information could not be retrieved.
3. The system does not present potentially outdated information as current.
4. No reservation, loan, circulation, or financial records are modified.
5. The user may retry the retrieval operation.
6. If the user retries, the use case resumes at Step 3.
7. Otherwise, the use case ends.
### 1b. Unauthorized Reservation Access
1. The system determines that the user is not authorized to view the requested member's reservations.
2. The system rejects the request.
3. The system displays a message explaining that access is not permitted.
4. No reservation information is disclosed.
5. No system records are modified.
6. The use case ends.
### 4b. Reservation Status Changes During Retrieval
1. The system detects that reservation information has changed while the requested information is being retrieved.
2. The system retrieves the current reservation state.
3. The system uses the updated information when determining statuses, queue positions, and hold expiration times.
4. The use case continues at Step 5.
## Special Requirements
### Reservation Information
- Each reservation displays its associated library title.
- Each reservation displays its original creation date.
- Each reservation displays its current status.
- Waiting reservations display their current queue positions.
- On Hold reservations display their hold expiration dates and times.
- Temporarily Suspended reservations display their status without additional explanations.
- Temporarily Suspended reservations do not display their own queue positions.
- Canceled, Expired, and Fulfilled reservations remain available through reservation history.
- No separate detailed reservation view is required.
### Active Reservations
- Active Reservations includes Waiting, On Hold, and Temporarily Suspended reservations.
- Active reservations are ordered by their original creation timestamps, oldest first.
- The system displays the Active Reservations section even when no active reservations exist.
- When the section is empty, the system displays "No active reservations."
### Reservation History
- Reservation History includes Canceled, Expired, and Fulfilled reservations.
- Historical reservations are ordered by the dates they became inactive, newest first.
- The system displays the Reservation History section even when no historical reservations exist.
- When the section is empty, the system displays "No reservation history."
- Historical reservations are retained rather than deleted when they become inactive.
### Queue Position Calculation
- Queue positions are calculated using all outstanding reservations associated with a library title.
- Temporarily suspended reservations remain included in queue position calculations.
- Reservation priority is determined by the original creation timestamp.
- Viewing reservations does not change reservation priority.
- Queue positions may change when earlier reservations are fulfilled, canceled, or expired.
- The system calculates current queue positions when reservation information is retrieved or refreshed.
### Reservation Holds
- On Hold reservations display their hold expiration date and time.
- Holds remain valid for 72 hours from their creation timestamps unless fulfilled, canceled, or otherwise terminated under the established reservation rules.
- Viewing hold information does not extend or modify the hold period.
- The system displays current hold information when the reservation list is retrieved or refreshed.
### Temporarily Suspended Reservations
- Temporarily suspended reservations remain classified as active reservations.
- The system displays their Temporarily Suspended status.
- The system does not display the reason for temporary suspension in the reservation list.
- The system does not display their individual queue positions.
- Temporarily suspended reservations retain their original timestamps and priority.
- Viewing a temporarily suspended reservation does not change its eligibility.
### Librarian Access
- Librarians may view reservations belonging to a selected member.
- Librarians must identify the member whose reservations they wish to view.
- Librarians see the same reservation information available to that member.
- Librarians are not provided with a library-wide reservation list through this use case.
- Librarians may initiate cancellation of an eligible reservation through UC-05: Cancel Reservation.
### Information Refresh
- The system retrieves current reservation information when the reservation list is opened.
- Users may manually request updated information.
- The system retrieves updated reservation statuses, queue positions, and hold expiration times when refreshed.
- Reservation information is not automatically refreshed in the background.
- Underlying reservation records remain authoritative even when previously displayed information becomes outdated.
- Subsequent reservation cancellation and checkout operations must independently validate the current reservation state.
### Access Control
- Members may view only their own reservation information.
- Librarians may view reservation information for a selected member.
- Users must be authenticated and authorized before reservation information is disclosed.
- Unauthorized users cannot access another member's reservation information.
### Transaction Consistency
- Viewing reservations is a read-only operation.
- Viewing reservation information does not modify reservation statuses, queue priorities, holds, loans, or financial records.
- Retrieval failures do not modify system records.
- Invalid or unauthorized requests must not modify system records.
- Reservation information must be retrieved consistently so that displayed statuses and related information correspond to the same reservation state.
### User Feedback
- The system displays both Active Reservations and Reservation History sections.
- Empty sections display an appropriate informational message.
- The system displays current reservation information when requested.
- The system provides a specific message when reservation retrieval fails.
- Users may retry unsuccessful retrieval operations.
- The system informs users when access to reservation information is not permitted.
## Technology and Data Variations List
### 2a. Member Identification
- Members are identified through their authenticated sessions.
- Librarians identify members using their membership identifiers.
### 3a. Reservation Retrieval
- The system retrieves active and historical reservations associated with the identified member.
- The system retrieves the current reservation statuses and relevant hold information.
### 5a. Queue Position
- Queue positions are calculated from outstanding reservations ordered by their original creation timestamps.
- Temporarily suspended reservations are included in the calculation even though their positions are not displayed.
### 11a. Reservation Presentation
- Active Reservations and Reservation History are presented as separate sections.
- Each section remains visible when empty.
- The system displays basic reservation information without requiring a separate detailed view.
### 13a. Manual Refresh
- Users may request updated reservation information through the application interface.
- The system retrieves current information in response to the request.
## Frequency of Occurrence
- Expected to occur regularly during normal library operations.
- Members may check reservation statuses and queue positions multiple times while waiting for requested titles.
- Librarians may view reservations when assisting members.
## Miscellaneous
- View Reservations is a read-only use case.
- Reservation creation is handled through UC-04: Reserve Item.
- Reservation cancellation is handled through UC-05: Cancel Reservation.
- Physical checkout is handled through the Borrow Item use case.