# Use Case 17: Add Physical Copy
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
### Stakeholders and Interests
- **Librarian:** Wants to register individual physical copies under existing library titles and establish their initial circulation availability.
- **Member:** Wants newly acquired resources to become available for borrowing or reservation when appropriate.
- **Library:** Wants accurate physical copy records, unique copy identifiers, and consistent circulation information.
### Preconditions
- The librarian is authenticated and authorized to manage physical copies.
- The associated library title exists and is active.
### Success Guarantee
- A new physical copy is registered under the correct library title.
- The copy receives a unique identifier.
- The copy's initial condition and availability are recorded.
- The copy becomes eligible for circulation when appropriate.
- Outstanding reservations are evaluated if the copy becomes available.
### Minimal Guarantee
- Invalid copy registrations do not create physical copy records.
- Failed operations do not leave incomplete or inconsistent copy records.
- Existing titles, copies, loans, and reservations remain unchanged by failed registration.
- The system informs the librarian when registration cannot be completed.
## Main Success Scenario
1. The librarian requests to add a physical copy.
2. The system requests the associated library title.
3. The librarian identifies the library title.
4. The system retrieves the title and verifies that it is active.
5. The system requests the new copy's initial condition and availability.
6. The librarian provides the copy's initial availability and accepts or changes the default Good condition.
7. The system validates the selected condition and availability.
8. The system assigns a unique physical copy identifier.
9. The system creates the physical copy and associates it with the selected library title.
10. The system records the copy's initial condition and availability.
11. If the copy is available for circulation, the system evaluates outstanding reservations for the associated title.
12. The system updates the title's available copy information.
13. The system confirms successful registration and presents the new copy identifier.
14. The use case ends.
## Extensions
### 3a. Library Title Not Found
1. The system cannot locate the specified library title.
2. The system informs the librarian that the title was not found.
3. The librarian may identify another title or end the interaction.
4. No physical copy is created.
### 4a. Library Title Is Inactive
1. The system determines that the selected library title has been removed from circulation.
2. The system rejects the copy registration.
3. The system informs the librarian that the title must be restored before additional copies can be registered.
4. No physical copy is created.
5. The use case ends.
### 6a. Librarian Selects Unavailable
1. The librarian specifies that the copy is initially Unavailable.
2. The system records the selected availability.
3. The use case continues at Step 7.
### 6b. Librarian Specifies a Different Condition
1. The librarian replaces the default Good condition with another supported condition.
2. The system records the selected condition.
3. The use case continues at Step 7.
### 7a. Invalid Condition or Availability
1. The system determines that the selected condition or availability is invalid.
2. The system identifies the invalid information.
3. The system rejects the proposed registration.
4. The librarian may correct the information and resubmit it.
5. If corrected, the use case resumes at Step 7.
6. Otherwise, the use case ends without creating a physical copy.
### 7b. Condition Conflicts with Availability
1. The system determines that the copy is unsuitable for circulation but has been designated Available.
2. The system rejects the conflicting combination.
3. The system informs the librarian that unsuitable copies cannot be Available.
4. The librarian may correct the condition or availability.
5. If corrected, the use case resumes at Step 7.
6. Otherwise, the use case ends without creating a physical copy.
### 9a. Physical Copy Creation Fails
1. The system encounters an error while creating the physical copy.
2. The system prevents incomplete or inconsistent copy records.
3. No new physical copy is retained.
4. Existing title and copy records remain unchanged.
5. The system informs the librarian that registration failed.
6. The librarian may retry or end the interaction.
### 11a. Copy Is Initially Unavailable
1. The system determines that the new copy is not available for circulation.
2. The system does not assign the copy to an outstanding reservation.
3. The copy remains Unavailable.
4. The use case continues at Step 12.
### 11b. Outstanding Reservations Exist
1. The system identifies outstanding reservations for the associated title.
2. The system evaluates reservations according to the established priority and eligibility rules.
3. If an eligible reservation exists, the system places the new copy on hold for that member.
4. The system initiates the appropriate reservation notification.
5. The use case continues at Step 12.
### 11c. No Eligible Reservations Exist
1. The system determines that no outstanding reservation is currently eligible to receive the copy.
2. The copy becomes available for general borrowing.
3. The use case continues at Step 12.
### 12a. First Active Physical Copy
1. The system determines that this is the title's first active physical copy.
2. The system makes the title visible in the member-facing catalog.
3. The system reflects the copy's current circulation availability.
4. The use case continues at Step 13.
### 1a. Librarian Cancels Registration
1. The librarian cancels the operation before the new copy is created.
2. The system discards the proposed registration information.
3. No physical copy is created.
4. The use case ends.
### 1b. Unauthorized Copy Registration
1. The system determines that the user is not authorized to register physical copies.
2. The system rejects the request.
3. No physical copy records are modified.
4. The use case ends.
## Special Requirements
- Only authenticated, authorized librarians may register physical copies.
- Every physical copy must be associated with an existing, active library title.
- Physical copies cannot be registered under removed titles.
- Every physical copy must have a unique identifier.
- The system must record each copy's initial condition and availability.
- The default initial condition must be Good.
- Librarians may specify another supported condition.
- Librarians may initially designate copies as Available or Unavailable.
- Copies unsuitable for circulation cannot be designated Available.
- Invalid condition and availability combinations must be rejected.
- Registering a physical copy must not modify the associated title's descriptive information.
- New copies designated Available must be evaluated against outstanding reservations before general borrowing is permitted.
- Reservation assignment must follow established priority and eligibility rules.
- Copies assigned to reservations must be placed on hold for the appropriate members.
- Copies initially designated Unavailable must not be assigned to reservations or borrowed.
- Registering the first active physical copy must make an active title visible in the member-facing catalog.
- Copy registration must not create new library title records.
- Invalid or failed registration operations must not leave incomplete or inconsistent records.
## Technology and Data Variations List
### 3a. Library Title Identification
- The librarian identifies the associated library title using its catalog identifier.
### 6a. Initial Availability
- The librarian may designate the copy Available or Unavailable.
### 6b. Initial Condition
- The system defaults to Good condition.
- The librarian may specify another supported condition.
### 8a. Physical Copy Identifier
- The system assigns a unique identifier to the new physical copy.
## Frequency of Occurrence
- Expected to occur regularly when the library acquires additional copies of existing titles.
## Miscellaneous
- This use case registers individual physical copies rather than library titles.
- Library title creation is handled through UC-14: Add Library Title.
- Existing physical copy information is maintained through separate copy management use cases.
- Physical copy removal is handled through a separate use case.