# Use Case 8: View Member Account
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Member
**Supporting Actor:** Librarian
### Stakeholders and Interests
- **Member:** Wants to review personal information, membership status, current loans, borrowing history, reservations, outstanding charges, and payment history.
- **Librarian:** Wants to review a member's account information and access relevant administrative details when assisting members.
- **Library:** Wants to provide accurate account information while protecting member privacy and preserving historical records.
### Preconditions
- The user is authenticated.
- The user is authorized to access the requested member account.
### Success Guarantee
- The system presents the member's account information.
- The member can review borrowing, reservation, and financial information.
- Available account information remains accessible if an unrelated section cannot be retrieved.
- No account, loan, reservation, or financial records are modified.
### Minimal Guarantee
- Unauthorized users cannot access another member's account information.
- Failed retrieval operations do not modify system records.
- The system identifies information that could not be retrieved.
## Main Success Scenario
1. The member requests to view their account.
2. The system identifies the member through the authenticated session.
3. The system retrieves the member's account information.
4. The system determines the member's current loan count, active reservation count, and total outstanding balance.
5. The system presents an account overview containing the member's membership status and the calculated account summary.
6. The member requests to view an account information category.
7. The system retrieves the requested information.
8. The system presents the information associated with the selected category.
9. The member reviews the information.
10. The member may request another category or updated information.
11. The system retrieves and presents the requested information.
12. The member ends the interaction.
## Extensions
### 1a. Librarian Views a Member's Account
1. An authenticated librarian requests to view a member's account.
2. The system requests the member's identifier.
3. The librarian identifies the member.
4. The system retrieves the corresponding account.
5. The system verifies that the librarian is authorized to access the account.
6. The system provides the librarian with access to the member's account information and applicable administrative details.
7. The use case continues at Step 4.
### 3a. Member Account Not Found
1. The system cannot locate the specified member account.
2. The system informs the user that the account was not found.
3. No records are modified.
4. The librarian may provide another member identifier or end the interaction.
### 6a. Member Requests Personal Information
1. The member requests their personal information.
2. The system retrieves the member's name, email address, phone number, mailing address, registration date, and membership status.
3. The system presents the information.
4. The use case continues at Step 9.
### 6b. Member Requests Borrowing Information
1. The member requests their borrowing information.
2. The system retrieves current loans and borrowing history.
3. The system identifies the status of each unresolved loan.
4. The system presents current loans with their titles, resource types, checkout dates, due dates, and statuses.
5. The system presents borrowing history with titles, resource types, checkout dates, and return dates when applicable.
6. The use case continues at Step 9.
### 6c. Member Requests Reservation Information
1. The member requests their reservation information.
2. The system retrieves active reservations and reservation history.
3. The system determines applicable queue positions and hold expiration times.
4. The system presents each reservation's title, creation date, and status.
5. The system includes queue positions for Waiting reservations and expiration times for On Hold reservations.
6. The use case continues at Step 9.
### 6d. Member Requests Financial Information
1. The member requests their financial information.
2. The system retrieves outstanding charges and payment history.
3. The system determines the current outstanding balance.
4. The system presents each outstanding charge's associated title, charge type, and outstanding amount.
5. The system presents completed payments with their payment dates, amounts, and associated charges.
6. The use case continues at Step 9.
### 7a. Requested Category Has No Records
1. The system determines that the requested category contains no applicable records.
2. The system presents an appropriate informational message.
3. The use case continues at Step 9.
### 7b. Account Information Retrieval Fails
1. The system cannot retrieve the requested account information.
2. The system displays an error message identifying the affected information.
3. Successfully retrieved information from other account categories remains accessible.
4. The system does not present outdated information as current.
5. No system records are modified.
6. The user may retry the request, select another category, or end the interaction.
### 7c. Account Information Changes During Retrieval
1. The system detects that the requested information has changed.
2. The system retrieves the current information.
3. The system presents the updated information.
4. The use case continues at Step 9.
### 10a. Member Requests Updated Information
1. The member requests updated account information.
2. The system retrieves the current information.
3. The system updates the applicable account summary and details.
4. The use case continues at Step 9.
### 1b. Unauthorized Account Access
1. The system determines that the user is not authorized to access the requested account.
2. The system rejects the request.
3. The system displays an appropriate authorization message.
4. No account information is disclosed.
5. No system records are modified.
6. The use case ends.
## Special Requirements
- Members may view only their own account information.
- Authorized librarians may view accounts belonging to selected members.
- The account overview must include membership status, current loan count, active reservation count, and total outstanding balance.
- Personal information must include the member's name, email address, phone number, mailing address, registration date, and membership status.
- Current loans must distinguish On Time, Overdue, and Lost statuses.
- Unresolved lost items must remain in current borrowing activity.
- Borrowing history must remain available for retired titles and physical copies.
- Waiting reservations must display their queue positions.
- Temporarily suspended reservations must display their status without additional explanation.
- On Hold reservations must display their hold expiration times.
- Reservation queue positions must account for all outstanding reservations, including temporarily suspended reservations.
- Financial information must include outstanding overdue fines, replacement charges, and completed payments.
- Outstanding fine amounts must reflect current calculations.
- Librarians may view additional loan identifiers, physical copy identifiers, historical due dates, and applicable financial information.
- Retrieval failures in one category must not prevent access to successfully retrieved information from other categories.
- The system must not present outdated information as current.
- Viewing account information must not modify system records.
## Technology and Data Variations List
### 2a. Member Identification
- Members are identified through their authenticated sessions.
- Librarians identify members using membership identifiers.
### 6a. Account Information Category
- The user may request personal information, borrowing information, reservation information, or financial information.
### 8a. Administrative Information
- Members receive information appropriate to their accounts.
- Authorized librarians receive additional administrative loan and financial details.
## Frequency of Occurrence
- Expected to occur regularly during normal library operations.
- Exact usage frequency has not been established.
## Miscellaneous
- View Member Account is a read-only use case.
- Reservation creation and cancellation are handled through separate use cases.
- Borrowing, returning, and lost-item processing are handled through separate use cases.
- Payment processing and member information updates are handled through separate use cases.