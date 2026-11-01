# Use Case 10: Register Member
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
**Supporting Actor:** Email Service
### Stakeholders and Interests
- **Librarian:** Wants to register new members accurately and efficiently.
- **Member:** Wants to obtain an active library membership and establish secure login credentials.
- **Library:** Wants accurate member records, unique memberships, and controlled registration.
### Preconditions
- The librarian is authenticated and authorized to register members.
### Success Guarantee
- A new member account is created with a unique membership identifier.
- The member's registration information is recorded.
- The member's initial membership status is Active.
- The system initiates an email invitation for password setup.
- The member account is preserved even if invitation delivery fails.
### Minimal Guarantee
- Invalid registration requests do not create member accounts.
- Failed registration operations do not leave incomplete member records.
- Existing member accounts remain unchanged.
- The system informs the librarian when registration cannot be completed.
## Main Success Scenario
1. The librarian initiates member registration.
2. The system requests the new member's registration information.
3. The librarian provides the member's name, email address, and any optional contact information.
4. The system validates the required information.
5. The system verifies that the email address is not already registered.
6. The system creates a new member account.
7. The system assigns a unique membership identifier, records the registration date, and sets the membership status to Active.
8. The system confirms successful registration and presents the new membership identifier.
9. The system sends a password setup invitation to the member's registered email address.
10. The use case ends.
## Extensions
### 4a. Required Information Is Missing or Invalid
1. The system determines that the member's name or email address is missing or invalid.
2. The system identifies the invalid information.
3. The librarian corrects the information or cancels registration.
4. If corrected, the use case resumes at Step 4.
5. If canceled, the use case ends without creating an account.
### 5a. Email Address Is Already Registered
1. The system determines that the email address is associated with an existing member account.
2. The system rejects the registration request and explains the reason.
3. The librarian may provide a different email address or cancel registration.
4. If corrected, the use case resumes at Step 5.
5. If canceled, the use case ends without creating an account.
### 3a. Librarian Cancels Registration
1. The librarian cancels registration before the account is created.
2. The system discards the proposed registration information.
3. No new member account is created.
4. The use case ends.
### 6a. Member Account Creation Fails
1. The system encounters an error while creating the member account.
2. The system prevents incomplete or inconsistent member records.
3. The system informs the librarian that registration failed.
4. No new member account is retained.
5. The librarian may retry registration or end the interaction.
### 9a. Password Setup Invitation Cannot Be Delivered
1. The system cannot deliver the password setup invitation.
2. The system informs the librarian that registration succeeded but invitation delivery failed.
3. The newly created member account remains Active.
4. The system allows the invitation to be resent.
5. The member cannot sign in until password setup is completed.
6. The use case ends.
### 1a. Unauthorized Registration Attempt
1. The system determines that the user is not authorized to register members.
2. The system rejects the request.
3. No member account is created.
4. The use case ends.
## Special Requirements
- Only authenticated, authorized librarians may register new members.
- Members cannot register themselves.
- Member name, email address, and phone number are required.
- Mailing address is optional.
- Each member must have a unique email address.
- Each member must receive a unique membership identifier.
- The system must record the registration date.
- Newly registered members must initially have an Active membership status.
- The system must send a password setup invitation to the registered email address.
- Members must establish their own passwords before signing in.
- Librarians must not create or receive members' passwords.
- Failed invitation delivery must not reverse successful registration.
- Password setup invitations may be resent without creating duplicate accounts.
- Invalid registration requests must not modify existing member records.
- Registration failures must not leave incomplete member accounts.
## Technology and Data Variations List
### 7a. Membership Identifier
- The system automatically assigns a unique membership identifier.
### 9a. Password Setup Invitation
- The system delivers password setup invitations through email.
- Password creation is completed by the member through the authentication process.
## Frequency of Occurrence
- Expected to occur regularly as new members join the library.
## Miscellaneous
- Member registration is performed exclusively by librarians.
- Registration creates an Active membership but does not establish the member's password.
- Password setup and subsequent authentication are handled through the authentication functionality.
- Member information updates and membership status changes are handled through separate use cases.