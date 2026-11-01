# Use Case 14: Add Library Title
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
### Stakeholders and Interests
- **Librarian:** Wants to register new library titles accurately so physical copies can be managed and circulated.
- **Member:** Wants the catalog to contain accurate information about resources available through the library.
- **Library:** Wants unique catalog records, accurate replacement costs, and a clear distinction between library titles and physical copies.
### Preconditions
- The librarian is authenticated and authorized to manage library titles.
### Success Guarantee
- A new library title is created with the required catalog information.
- The title has a unique identifier and valid replacement cost.
- The title is available for subsequent physical copy registration.
- The title remains hidden from the member-facing catalog until at least one active physical copy exists.
### Minimal Guarantee
- Invalid title information does not result in a new catalog record.
- Duplicate title identifiers are rejected.
- Failed operations do not leave incomplete catalog records.
- Existing library titles and physical copies remain unchanged.
## Main Success Scenario
1. The librarian requests to add a library title.
2. The system requests the title's catalog information.
3. The librarian provides the title, resource type, unique identifier, replacement cost, and optional creator information.
4. The system validates the supplied information.
5. The system verifies that the identifier is not already associated with an existing library title.
6. The system creates the new library title.
7. The system records the supplied catalog information.
8. The system determines that the title has no registered physical copies.
9. The system excludes the title from the member-facing catalog until an active physical copy is registered.
10. The system confirms successful creation of the library title.
11. The use case ends.
## Extensions
### 3a. Librarian Cancels Title Creation
1. The librarian cancels the operation before the title is created.
2. The system discards the proposed title information.
3. No new catalog record is created.
4. The use case ends.
### 4a. Required Information Is Missing or Invalid
1. The system determines that required catalog information is missing or invalid.
2. The system identifies the invalid information.
3. The system rejects the proposed title.
4. The librarian may correct the information and resubmit it.
5. If corrected, the use case resumes at Step 4.
6. Otherwise, the use case ends without creating a title.
### 4b. Invalid Replacement Cost
1. The system determines that the replacement cost is zero, negative, or otherwise invalid.
2. The system rejects the proposed replacement cost.
3. The system informs the librarian that a positive replacement cost is required.
4. The librarian may provide a valid replacement cost or cancel the operation.
5. If corrected, the use case resumes at Step 4.
6. Otherwise, the use case ends without creating a title.
### 5a. Duplicate Title Identifier
1. The system determines that the supplied identifier already exists in the catalog.
2. The system rejects the proposed title.
3. The system informs the librarian that the title identifier is already registered.
4. The librarian may provide a different identifier or cancel the operation.
5. If corrected, the use case resumes at Step 5.
6. Otherwise, the use case ends without creating a title.
### 6a. Title Creation Fails
1. The system encounters an error while creating the library title.
2. The system prevents incomplete or inconsistent catalog updates.
3. No new title record is retained.
4. Existing titles and physical copies remain unchanged.
5. The system informs the librarian that the operation failed.
6. The librarian may retry or end the interaction.
### 1a. Unauthorized Title Creation
1. The system determines that the user is not authorized to create library titles.
2. The system rejects the request.
3. No catalog records are modified.
4. The use case ends.
## Special Requirements
- Only authenticated, authorized librarians may create library titles.
- Each library title must have a unique identifier.
- Required information includes title, resource type, identifier, and replacement cost.
- Creator information is optional.
- Supported resource types are Book, Audiobook, and DVD.
- Replacement costs must be greater than zero.
- Duplicate title identifiers must be rejected.
- Library titles and physical copies must be managed as separate entities.
- Creating a library title must not automatically create a physical copy.
- Library titles may exist without physical copies.
- Titles without active physical copies must remain hidden from the member-facing catalog.
- Titles without active physical copies cannot be borrowed or reserved.
- A title becomes visible to members when at least one active physical copy is registered.
- Invalid title creation requests must not modify existing catalog records.
- Failed title creation operations must not leave incomplete records.
## Technology and Data Variations List
### 3a. Title Identifier
- Books may use ISBN identifiers.
- Audiobooks and DVDs may use equivalent catalog identifiers.
### 3b. Resource Type
- The librarian identifies the resource type as Book, Audiobook, or DVD.
### 3c. Optional Creator Information
- Creator information may be provided when available.
- A missing creator does not prevent title creation.
## Frequency of Occurrence
- Expected to occur periodically when the library acquires new titles.
## Miscellaneous
- This use case creates library title records but does not register physical copies.
- Additional copies of existing titles are registered through the Add Physical Copy use case.
- Existing title information is maintained through separate catalog management use cases