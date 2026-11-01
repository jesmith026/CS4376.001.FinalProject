# Use Case 18: Update Physical Copy
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
### Stakeholders and Interests
- **Librarian:** Wants to correct physical copy identifiers and maintain accurate condition information.
- **Member:** Wants library copies to be accurately identified and unsuitable copies to be prevented from circulation.
- **Library:** Wants accurate physical copy records while preserving existing borrowing and reservation associations.
### Preconditions
- The librarian is authenticated and authorized to manage physical copies.
- The physical copy exists.
### Success Guarantee
- The requested physical copy information is updated.
- All updated attributes satisfy the applicable validation rules.
- Existing loan and reservation associations remain intact.
- The copy's circulation status is not directly changed by the update.
- Copies unsuitable for circulation are prevented from being borrowed.
### Minimal Guarantee
- Invalid updates do not modify physical copy records.
- Failed operations do not leave partially updated records.
- Existing loans and reservations remain unchanged by failed updates.
- The system informs the librarian when an update cannot be completed.
## Main Success Scenario
1. The librarian requests to update a physical copy.
2. The system requests the copy's identifier.
3. The librarian identifies the physical copy.
4. The system retrieves and presents the copy's current identifier and condition information.
5. The librarian proposes changes to the copy's identifier, condition, or both.
6. The system validates the proposed changes.
7. The system verifies that any updated copy identifier remains unique.
8. The system updates the physical copy's information.
9. The system preserves the copy's existing circulation status and associated loans or reservations.
10. The system confirms the successful update.
11. The use case ends.
## Extensions
### 3a. Physical Copy Not Found
1. The system cannot locate the specified physical copy.
2. The system informs the librarian that the copy was not found.
3. The librarian may identify another copy or end the interaction.
4. No physical copy records are modified.
### 5a. Librarian Cancels Update
1. The librarian cancels the operation before the changes are saved.
2. The system discards the proposed changes.
3. The physical copy's existing information remains unchanged.
4. The use case ends.
### 6a. Invalid Physical Copy Information
1. The system determines that one or more proposed values are invalid.
2. The system identifies the invalid information.
3. The system rejects the proposed update.
4. The librarian may correct the information and resubmit it.
5. If corrected, the use case resumes at Step 6.
6. Otherwise, the use case ends without modifying the copy.
### 7a. Duplicate Physical Copy Identifier
1. The system determines that the proposed identifier is already assigned to another physical copy.
2. The system rejects the proposed update.
3. The system informs the librarian that the identifier is already in use.
4. The librarian may provide another identifier or cancel the operation.
5. If corrected, the use case resumes at Step 7.
6. Otherwise, the use case ends without modifying the copy.
### 8a. Physical Copy Update Fails
1. The system encounters an error while updating the physical copy.
2. The system prevents partial or inconsistent changes.
3. The copy's previous information remains unchanged.
4. Existing loan and reservation associations remain unchanged.
5. The system informs the librarian that the update failed.
6. The librarian may retry or end the interaction.
### 8b. Copy Condition Becomes Unsuitable for Circulation
1. The system determines that the updated condition makes the copy unsuitable for circulation.
2. The system records the updated condition.
3. The system prevents the copy from being borrowed while unsuitable.
4. The system informs the librarian that the copy is unsuitable for circulation.
5. The librarian may initiate UC-17: Remove Physical Copy.
6. If the librarian does not initiate removal, the copy remains registered but cannot be borrowed while unsuitable.
7. The use case ends.
### 9a. Physical Copy Is Currently Borrowed
1. The system identifies an active loan associated with the copy.
2. The system preserves the loan and its original terms.
3. The system retains the copy's Borrowed status.
4. The updated identifier or condition remains associated with the same physical copy.
5. The use case continues at Step 10.
### 9b. Physical Copy Is Currently On Hold
1. The system identifies an active reservation hold associated with the copy.
2. The system preserves the hold and associated reservation.
3. The system retains the copy's On Hold status.
4. The updated identifier or condition remains associated with the same physical copy.
5. The use case continues at Step 10.
### 1a. Unauthorized Physical Copy Update
1. The system determines that the user is not authorized to update physical copies.
2. The system rejects the request.
3. No physical copy records are modified.
4. The use case ends.
## Special Requirements
- Only authenticated, authorized librarians may update physical copies.
- Librarians may update physical copy identifiers and condition information.
- Physical copy identifiers must remain unique.
- A physical copy's associated library title cannot be changed through this use case.
- Direct circulation availability changes are not permitted through this use case.
- Borrowed and On Hold statuses cannot be manually assigned or removed through this use case.
- Identifier and condition corrections are permitted while copies are borrowed or on hold.
- Updating a copy must preserve existing loan and reservation associations.
- Condition changes must not alter existing loan terms.
- Copies assessed as unsuitable for circulation must not be eligible for borrowing.
- Updating a copy's condition must not automatically remove the copy from the library.
- Librarians may initiate Remove Physical Copy when a copy becomes unsuitable for circulation.
- Removing a copy from circulation must be handled through UC-17: Remove Physical Copy.
- Invalid updates must not modify physical copy records.
- Failed updates must not leave incomplete or inconsistent records.
## Technology and Data Variations List
### 3a. Physical Copy Identification
- The librarian may identify the copy by scanning or manually entering its unique identifier.
### 5a. Updatable Information
- The librarian may update the copy's identifier, condition, or both.
### 8a. Condition Assessment
- The librarian records the assessed physical condition.
- Circulation suitability is determined according to the library's established condition policies.
## Frequency of Occurrence
- Expected to occur periodically when physical copy identifiers or condition information requires correction.
## Miscellaneous
- This use case updates physical copy information without directly changing circulation status.
- Physical copy registration is handled through UC-17: Add Physical Copy.
- Physical copy removal is handled through UC-19: Remove Physical Copy.
- Borrowing and returning physical copies are handled through their respective use cases.