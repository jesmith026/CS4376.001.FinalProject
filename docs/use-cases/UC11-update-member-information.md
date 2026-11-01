# Use Case 11: Update Member Information
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
**Supporting Actor:** Member
### Stakeholders and Interests
- **Librarian:** Wants to maintain accurate member information.
- **Member:** Wants personal and contact information to remain accurate without losing access to their account.
- **Library:** Wants reliable member records, unique email addresses, and controlled access to member information.
### Preconditions
- The librarian is authenticated and authorized to update member information.
- The member account exists.
### Success Guarantee
- Valid changes to the member's personal and contact information are saved.
- If an email address change is requested, the new address remains pending until verified.
- The member's existing email address remains active until verification succeeds.
- Membership identifiers, registration dates, and membership statuses remain unchanged.
### Minimal Guarantee
- Invalid updates do not modify existing member information.
- Failed updates do not leave partially modified member records.
- Unverified email addresses do not replace existing email addresses.
- The system informs the librarian when an update cannot be completed.
## Main Success Scenario
1. The librarian requests to update a member's information.
2. The system requests the member's identifier.
3. The librarian identifies the member.
4. The system retrieves and presents the member's current information.
5. The librarian proposes changes to one or more permitted fields.
6. The system validates all proposed changes.
7. The system verifies that any proposed email address is not already associated with another member.
8. The system saves the valid changes to the member's personal and contact information.
9. If an email address change was requested, the system initiates verification of the proposed address while retaining the existing address.
10. The system confirms the completed updates and identifies any email change awaiting verification.
11. The use case ends.
## Extensions
### 3a. Member Account Not Found
1. The system cannot locate the specified member account.
2. The system informs the librarian that the member was not found.
3. The librarian may provide another member identifier or end the interaction.
4. No member records are modified.
### 5a. Librarian Cancels the Update
1. The librarian cancels the operation before submitting the proposed changes.
2. The system discards the proposed changes.
3. The member's existing information remains unchanged.
4. The use case ends.
### 6a. Proposed Information Is Invalid
1. The system determines that one or more proposed values are invalid.
2. The system identifies the invalid information.
3. The system rejects the entire proposed update.
4. The librarian may correct the information and resubmit it.
5. If corrected, the use case resumes at Step 6.
6. Otherwise, the use case ends without modifying the member's information.
### 7a. Email Address Is Already Registered
1. The system determines that the proposed email address is associated with another member account.
2. The system rejects the proposed update.
3. The system informs the librarian that the email address is already in use.
4. The librarian may provide a different address or cancel the operation.
5. If corrected, the use case resumes at Step 7.
6. Otherwise, the use case ends without modifying the member's information.
### 8a. Member Information Update Fails
1. The system encounters an error while saving the proposed changes.
2. The system prevents partial or inconsistent updates.
3. The member's previously recorded information remains unchanged.
4. The system informs the librarian that the update failed.
5. The librarian may retry or end the interaction.
### 9a. Email Verification Is Required
1. The system identifies a proposed email address change.
2. The system sends a verification message to the proposed address.
3. The existing email address remains active for authentication and notifications.
4. The proposed address does not become effective until verification succeeds.
5. The use case continues at Step 10.
### 9b. Email Verification Is Completed
1. The member verifies the proposed email address.
2. The system confirms that the address remains eligible for use.
3. The system replaces the member's existing email address with the verified address.
4. The verified address becomes the member's email address for subsequent authentication and notifications.
### 9c. Email Verification Is Not Completed
1. The proposed email address remains unverified.
2. The member's existing email address remains active.
3. Any successfully saved non-email changes remain valid.
4. The unverified address is not used for authentication or notifications.
### 9d. Email Verification Message Cannot Be Delivered
1. The system cannot deliver the verification message.
2. The system reports the delivery failure.
3. The member's existing email address remains active.
4. Successfully saved non-email changes remain valid.
5. The verification message may be resent.
### 1a. Unauthorized Update Attempt
1. The system determines that the user is not authorized to update member information.
2. The system rejects the request.
3. No member information is modified.
4. The use case ends.
## Special Requirements
- Only authenticated, authorized librarians may update member information.
- Members cannot directly modify their personal or contact information.
- Librarians may update member names, email addresses, phone numbers, and mailing addresses.
- Membership identifiers and registration dates cannot be modified through this use case.
- Membership status changes are handled separately.
- Member names, email addresses, and phone numbers are required.
- Mailing addresses are optional.
- Email addresses must remain unique across member accounts.
- All proposed changes must pass validation before the update is accepted.
- Invalid updates must not modify member records.
- Non-email changes submitted together must be saved consistently.
- Email address changes require verification before becoming effective.
- Existing email addresses remain active until proposed replacements are verified.
- Unverified email addresses must not be used for authentication or notifications.
- Successfully saved non-email changes must not be reversed because email verification is incomplete or unsuccessful.
- Failed update operations must not leave inconsistent member records.
## Technology and Data Variations List
## Frequency of Occurrence
- Expected to occur periodically when members change or correct their personal information.
## Miscellaneous
- Member registration is handled through UC-10: Register Member.
- Membership status changes are handled through a separate use case.
- Members may view their information through UC-08: View Member Account.
- Technical email verification mechanisms will be addressed during system design.