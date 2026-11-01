# Use Case 19: Remove Physical Copy
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
### Stakeholders and Interests
- **Librarian:** Wants to remove individual physical copies from circulation when they are no longer suitable or needed.
- **Member:** Wants existing borrowing agreements preserved and reservations handled appropriately when copies are removed.
- **Library:** Wants accurate inventory records while preserving historical transactions and reservation priorities.
### Preconditions
- The librarian is authenticated and authorized to manage physical copies.
- The physical copy exists and has not already been removed.
### Success Guarantee
- The selected physical copy is removed from circulation.
- The copy can no longer be borrowed or assigned to reservations.
- Any associated reservation hold is released.
- Outstanding reservations are preserved or canceled according to the remaining active copies.
- The associated library title remains active.
- Historical records are preserved.
### Minimal Guarantee
- Unconfirmed removal requests do not modify system records.
- Borrowed copies cannot be removed while their loans are active.
- Invalid or failed operations do not leave inconsistent copy or reservation records.
- Existing loans and historical transactions remain intact.
## Main Success Scenario
1. The librarian requests to remove a physical copy.
2. The system requests the copy's identifier.
3. The librarian identifies the physical copy.
4. The system retrieves the copy and its current circulation information.
5. The system verifies that the copy is eligible for removal.
6. The system determines whether removing the copy will affect outstanding reservations.
7. The system presents the copy information and any reservation consequences.
8. The librarian confirms the removal.
9. The system removes the physical copy from circulation.
10. The system releases any reservation hold associated with the copy.
11. The system processes affected reservations according to the remaining active copies.
12. The system updates the associated title's availability information.
13. The system confirms successful removal of the physical copy.
14. The use case ends.
## Extensions
### 3a. Physical Copy Not Found
1. The system cannot locate the specified physical copy.
2. The system informs the librarian that the copy was not found.
3. The librarian may identify another copy or end the interaction.
4. No records are modified.
### 4a. Physical Copy Is Already Removed
1. The system determines that the copy has already been removed from circulation.
2. The system informs the librarian that the copy is no longer active.
3. No records are modified.
4. The use case ends.
### 5a. Physical Copy Is Currently Borrowed
1. The system determines that the copy has an active loan.
2. The system rejects the removal request.
3. The system informs the librarian that the copy cannot be removed until its loan is completed.
4. The existing loan and copy records remain unchanged.
5. The use case ends.
### 6a. Physical Copy Has an Active Hold
1. The system identifies an active reservation hold associated with the copy.
2. The system determines whether other active copies remain associated with the title.
3. The system informs the librarian that the hold will be released.
4. The use case continues at Step 7.
### 8a. Librarian Cancels Removal
1. The librarian declines confirmation or cancels the request.
2. The system discards the proposed removal.
3. The physical copy remains unchanged.
4. Existing reservations and holds remain unchanged.
5. The use case ends.
### 9a. Physical Copy Removal Fails
1. The system encounters an error while removing the physical copy.
2. The system prevents partial or inconsistent copy and reservation updates.
3. The copy retains its previous circulation status.
4. Existing reservations and holds remain unchanged.
5. The system informs the librarian that removal failed.
6. The librarian may retry or end the interaction.
### 10a. Physical Copy Has No Active Hold
1. The system determines that the copy has no associated active hold.
2. No hold release is required.
3. The use case continues at Step 11.
### 11a. Other Active Copies Remain
1. The system determines that the title has other active physical copies.
2. Outstanding title-level reservations remain active.
3. If the removed copy had an active hold, the affected reservation returns to the waiting queue with its original priority.
4. The system preserves reservation timestamps and ordering.
5. The use case continues at Step 12.
### 11b. Final Active Copy Is Removed
1. The system determines that no active physical copies remain associated with the title.
2. The system cancels all outstanding reservations for the title.
3. The system preserves the canceled reservation records.
4. The system initiates administrative cancellation notifications for affected members.
5. The associated library title remains active but is excluded from the member-facing catalog.
6. The use case continues at Step 12.
### 11c. Reservation Processing Fails
1. The system cannot complete the required reservation updates.
2. The system prevents inconsistent copy, reservation, or hold records.
3. The system reports that removal could not be completed consistently.
4. The use case ends without partially applying the removal.
### 13a. Reservation Cancellation Notification Fails
1. The system cannot deliver one or more cancellation notifications.
2. The completed copy removal remains valid.
3. Affected reservations remain canceled.
4. The system reports the notification failure as appropriate.
5. The use case ends.
### 1a. Unauthorized Physical Copy Removal
1. The system determines that the user is not authorized to remove physical copies.
2. The system rejects the request.
3. No physical copy or reservation records are modified.
4. The use case ends.
## Special Requirements
- Only authenticated, authorized librarians may remove physical copies.
- Removing a physical copy must require librarian confirmation.
- Borrowed copies cannot be removed while their loans remain active.
- Physical copies with active reservation holds may be removed.
- Removing a held copy must release its associated hold.
- Removed copies must not be eligible for borrowing or reservation assignment.
- Removing a physical copy must not automatically remove its associated library title.
- Outstanding title-level reservations must remain active when other active copies exist.
- Reservations affected by the removal of a held copy must retain their original creation timestamps and priorities when other active copies remain.
- Removing the final active copy must cancel outstanding reservations for the title.
- A title with no active copies must be excluded from the member-facing catalog.
- Administrative reservation cancellations must generate email notifications.
- Notification failures must not reverse completed removals.
- Removed copies must retain their original identifiers and historical records.
- Removed physical copies may be restored by authorized librarians.
- Restored copies must retain their original identifiers and borrowing histories.
- Restored copies must satisfy condition and circulation eligibility requirements before becoming available.
- Restoring a copy must not automatically restore canceled reservations or released holds.
- Invalid or failed removal operations must not leave inconsistent records.
## Technology and Data Variations List
### 3a. Physical Copy Identification
- The librarian may identify the physical copy by scanning or manually entering its unique identifier.
### 6a. Reservation Information
- The associated title may have additional active copies or no remaining active copies after removal.
### 13a. Removal Confirmation
- The system presents confirmation that the selected copy has been removed from circulation.
## Frequency of Occurrence
- Expected to occur periodically when physical copies are withdrawn from circulation.
## Miscellaneous
- Physical copy removal is a logical removal rather than permanent deletion of historical records.
- Updating copy identifiers and condition information is handled through UC-18: Update Physical Copy.
- Removing an entire library title is handled through UC-16: Remove Library Title.
- Borrowing and returning physical copies are handled through their respective use cases.
- Restoration of a removed physical copy is permitted but does not reinstate previously canceled reservations.