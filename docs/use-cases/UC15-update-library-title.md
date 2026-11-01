# Use Case 15: Update Library Title
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
### Stakeholders and Interests
- **Librarian:** Wants to correct or update catalog information for existing library titles.
- **Member:** Wants accurate catalog information without unexpected changes to existing borrowing agreements.
- **Library:** Wants accurate title records while maintaining valid associations with existing loans and reservations.
### Preconditions
- The librarian is authenticated and authorized to manage library titles.
- The library title exists.
### Success Guarantee
- The requested catalog information is updated.
- All updated attributes satisfy the applicable validation rules.
- Existing loans and reservations remain associated with the correct library title.
- Existing loan terms and transaction dates remain unchanged.
- The title's circulation status remains unchanged.
### Minimal Guarantee
- Invalid updates do not modify the library title.
- Failed operations do not leave partially updated catalog records.
- The system informs the librarian when an update cannot be completed.
## Main Success Scenario
1. The librarian requests to update a library title.
2. The system requests the title's identifier.
3. The librarian identifies the library title.
4. The system retrieves and presents the title's current catalog information.
5. The librarian proposes changes to one or more catalog attributes.
6. The system validates the proposed changes.
7. The system verifies that any updated title identifier remains unique.
8. The system updates the library title's catalog information.
9. The system maintains existing loan and reservation associations with the updated title.
10. The system confirms the successful update.
11. The use case ends.
## Extensions
### 3a. Library Title Not Found
1. The system cannot locate the specified library title.
2. The system informs the librarian that the title was not found.
3. The librarian may identify another title or end the interaction.
4. No catalog records are modified.
### 5a. Librarian Cancels Update
1. The librarian cancels the operation before the changes are saved.
2. The system discards the proposed changes.
3. The existing catalog information remains unchanged.
4. The use case ends.
### 6a. Invalid Catalog Information
1. The system determines that one or more proposed attributes are invalid.
2. The system identifies the invalid information.
3. The system rejects the proposed update.
4. The librarian may correct the information and resubmit it.
5. If corrected, the use case resumes at Step 6.
6. Otherwise, the use case ends without modifying the title.
### 6b. Invalid Replacement Cost
1. The system determines that the proposed replacement cost is zero, negative, or otherwise invalid.
2. The system rejects the proposed cost.
3. The system informs the librarian that a positive replacement cost is required.
4. The librarian may provide a valid cost or cancel the operation.
5. If corrected, the use case resumes at Step 6.
6. Otherwise, the use case ends without modifying the title.
### 7a. Duplicate Title Identifier
1. The system determines that the proposed identifier is already assigned to another library title.
2. The system rejects the proposed update.
3. The system informs the librarian that the identifier is already registered.
4. The librarian may provide another identifier or cancel the operation.
5. If corrected, the use case resumes at Step 7.
6. Otherwise, the use case ends without modifying the title.
### 8a. Title Update Fails
1. The system encounters an error while updating the library title.
2. The system prevents partial or inconsistent catalog changes.
3. The title's previous information remains unchanged.
4. Existing loan, reservation, and historical transaction records remain unchanged.
5. The system informs the librarian that the update failed.
6. The librarian may retry or end the interaction.
### 8b. Resource Type Is Changed
1. The system identifies a change to the title's resource type.
2. The system updates the title's resource type.
3. Future loans use the updated resource type and its applicable borrowing policies.
4. Historical views may display the updated resource type.
5. The use case continues at Step 9.
### 8c. Replacement Cost Is Changed
1. The system identifies a change to the title's replacement cost.
2. The updated value becomes the title's current replacement cost.
3. Subsequent fine and replacement-charge calculations use the updated cost according to the established financial policies.
4. The use case continues at Step 9.
### 8d. Library Title Is Retired
1. The system determines that the title is retired.
2. The system applies the same catalog update rules used for active titles.
3. The title retains its retired status.
4. Historical transactions remain associated with the updated title.
5. The use case continues at Step 9.
### 1a. Unauthorized Title Update
1. The system determines that the user is not authorized to update library titles.
2. The system rejects the request.
3. No catalog records are modified.
4. The use case ends.
## Special Requirements
- Only authenticated, authorized librarians may update library titles.
- Librarians may update title names, creators, resource types, identifiers, and replacement costs.
- Title identifiers must remain unique.
- Supported resource types are Book, Audiobook, and DVD.
- Replacement costs must remain greater than zero.
- Multiple catalog attributes may be updated in one operation.
- All proposed changes must pass validation before being saved.
- Active and retired library titles must follow the same update rules.
- Updating a retired title must not restore it to active circulation.
- Updating a title must not change its physical copies' circulation statuses.
- Existing loans must retain their original due dates and applicable daily fine rates.
- Future loans must use the title's updated resource type.
- Replacement cost changes must affect subsequent fine and replacement-charge calculations according to established financial policies.
- Existing loans and reservations must remain associated with the correct library title.
- Historical views may display updated catalog information.
- Original transaction dates and applicable loan terms must remain unchanged.
## Technology and Data Variations List
### 3a. Title Identification
- The librarian identifies the library title using its catalog identifier.
### 5a. Catalog Attributes
- The librarian may update one or more catalog attributes.
- Creator information may be added, modified, or removed.
### 7a. Identifier Validation
- Updated identifiers must satisfy the same uniqueness rules used when creating library titles.
## Frequency of Occurrence
- Expected to occur periodically when librarians correct or maintain catalog information.
## Miscellaneous
- This use case updates existing library titles but does not create or remove titles.
- Creating library titles is handled through UC-12: Add Library Title.
- Physical copy management is handled through separate use cases.
- Removing or retiring library titles is handled through a separate use case.