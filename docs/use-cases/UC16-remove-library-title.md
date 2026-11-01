# Use Case 16: Remove Library Title
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
### Stakeholders and Interests
- **Librarian:** Wants to remove library titles from circulation when they are no longer needed.
- **Member:** Wants existing loans to remain valid and to be informed when reservations are canceled.
- **Library:** Wants to control which resources may circulate while preserving historical records.
### Preconditions
- The librarian is authenticated and authorized to manage library titles.
- The library title exists and is currently active.
### Success Guarantee
- The selected library title is removed from active circulation.
- New borrowing and reservations for the title are prohibited.
- Outstanding reservations associated with the title are canceled.
- Existing loans remain valid with their original terms.
- Title, physical copy, borrowing, reservation, and financial records are preserved.
### Minimal Guarantee
- Unconfirmed removal requests do not modify system records.
- Invalid or failed removal operations do not leave inconsistent catalog or reservation records.
- Existing loans and historical records remain intact.
- The system informs the librarian when removal cannot be completed.
## Main Success Scenario
1. The librarian requests to remove a library title.
2. The system requests the title's identifier.
3. The librarian identifies the library title.
4. The system retrieves the title and its current circulation information.
5. The system identifies any outstanding reservations associated with the title.
6. The system informs the librarian that removing the title will prevent further circulation and cancel outstanding reservations.
7. The librarian confirms the removal.
8. The system removes the title from active circulation.
9. The system cancels outstanding reservations associated with the title.
10. The system preserves existing loans and their original terms.
11. The system confirms successful removal of the title.
12. The system sends cancellation notifications to members whose reservations were affected.
13. The use case ends.
## Extensions
### 3a. Library Title Not Found
1. The system cannot locate the specified library title.
2. The system informs the librarian that the title was not found.
3. The librarian may identify another title or end the interaction.
4. No catalog records are modified.
### 4a. Library Title Is Already Removed
1. The system determines that the title is no longer active.
2. The system informs the librarian that the title has already been removed from circulation.
3. No records are modified.
4. The use case ends.
### 5a. No Outstanding Reservations
1. The system determines that the title has no outstanding reservations.
2. No reservation cancellations are required.
3. The use case continues at Step 6.
### 7a. Librarian Cancels Removal
1. The librarian declines confirmation or cancels the request.
2. The system discards the proposed removal.
3. The library title remains active.
4. Existing loans and reservations remain unchanged.
5. The use case ends.
### 8a. Title Has Active Loans
1. The system determines that one or more physical copies are currently borrowed.
2. The system removes the title from active circulation.
3. Existing loans retain their original due dates and applicable loan terms.
4. Borrowed copies remain associated with their active loans.
5. The copies may be returned through the normal return process.
6. No new loans or reservations are permitted for the removed title.
7. The use case continues at Step 9.
### 8b. Title Removal Fails
1. The system encounters an error while processing the removal.
2. The system prevents partial or inconsistent catalog and reservation updates.
3. The title remains active.
4. Existing reservations remain unchanged.
5. The system informs the librarian that removal failed.
6. The librarian may retry or end the interaction.
### 9a. Outstanding Reservations Have Active Holds
1. The system identifies reservations with active holds.
2. The system cancels the affected reservations.
3. The system releases the associated holds.
4. The released copies remain unavailable for circulation because their title has been removed.
5. The use case continues at Step 10.
### 12a. Notification Delivery Fails
1. The system cannot deliver one or more reservation cancellation notifications.
2. The completed title removal remains valid.
3. The affected reservations remain canceled.
4. The system reports the notification failure as appropriate.
5. The use case ends.
### 1a. Unauthorized Title Removal
1. The system determines that the user is not authorized to remove library titles.
2. The system rejects the request.
3. No catalog or reservation records are modified.
4. The use case ends.
## Special Requirements
- Only authenticated, authorized librarians may remove library titles.
- Removing a title must require librarian confirmation.
- The system must identify outstanding reservations before removal.
- The librarian must be informed that outstanding reservations will be canceled.
- Removing a title must prevent further borrowing and reservations for that title.
- Physical copies associated with a removed title must not circulate while the title remains inactive.
- Existing loans must retain their original due dates and applicable loan terms.
- Borrowed copies must remain eligible for normal return processing.
- Outstanding reservations must be canceled when their associated title is removed.
- Active reservation holds associated with canceled reservations must be released.
- Members affected by administrative reservation cancellations must receive email notifications.
- Notification failures must not reverse completed title removals.
- Removing a title must not permanently delete its catalog or physical copy records.
- Historical borrowing, reservation, and financial records must be preserved.
- Removed titles must remain available for administrative access.
- Removed titles may be restored to active circulation by authorized librarians.
- Restoring a title must not restore previously canceled reservations.
- Invalid or failed removal operations must not leave inconsistent catalog or reservation records.
## Technology and Data Variations List
### 3a. Title Identification
- The librarian identifies the library title using its catalog identifier.
### 12a. Cancellation Notifications
- The system sends notifications to the registered email addresses of affected members.
## Frequency of Occurrence
- Expected to occur periodically when library titles are withdrawn from circulation.
## Miscellaneous
- Removing a title takes it out of active circulation without permanently deleting its records.
- Title removal is distinct from removing an individual physical copy which is handled through a separate use case.
- Existing loan completion is handled through UC-03: Return Item.
- Removed titles may be restored through catalog management.