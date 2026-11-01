# Use Case 7: View Borrowed Items
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Member
**Supporting Actor:** Librarian
### Stakeholders and Interests
- **Member:** Wants to view current loans, identify due dates, and review previous borrowing activity.
- **Librarian:** Wants to review a member's borrowing activity and access additional administrative loan details.
- **Library:** Wants to provide accurate borrowing information while protecting member privacy and preserving borrowing history.
### Preconditions
- The user is authenticated and authorized to view the requested borrowing information.
### Success Guarantee
- The system displays the member's current loans and borrowing history.
- Current loan statuses and relevant dates are presented accurately.
- Librarians can view additional administrative information.
- No system records are modified.
### Minimal Guarantee
- Retrieval failures do not alter system records.
- Unauthorized users cannot access another member's borrowing information.
- The system informs the user when information cannot be retrieved.
## Main Success Scenario
1. The member requests to view their borrowing activity.
2. The system identifies the member through the authenticated session.
3. The system retrieves the member's current loans and borrowing history.
4. The system determines the current status of each unresolved loan.
5. The system organizes unresolved loans into Current Loans and completed loans into Borrowing History.
6. The system sorts current loans by due date, earliest first.
7. The system sorts borrowing history by return date, newest first.
8. The system presents Current Loans, including each item's title, resource type, checkout date, due date, and status.
9. The system presents Borrowing History, including each item's title, resource type, checkout date, and return date when applicable.
10. The member reviews their borrowing information.
11. The member may request updated information.
12. The system retrieves and presents the updated borrowing information.
13. The member ends the interaction.
## Extensions
### 1a. Librarian Views a Member's Borrowing Activity
1. The librarian requests to view a member's borrowing activity.
2. The system requests the member's identifier.
3. The librarian identifies the member.
4. The system retrieves the member's account and verifies access authorization.
5. The system retrieves the member's borrowing activity.
6. The system additionally presents loan identifiers, physical copy identifiers, historical due dates, and applicable financial information.
7. The use case continues at Step 4.
### 3a. No Borrowing Records Found
1. The system determines that the member has no borrowing records.
2. The system displays "No currently borrowed items" under Current Loans.
3. The system displays "No borrowing history" under Borrowing History.
4. The member may refresh the information or end the interaction.
### 4a. Loan Is Overdue
1. The system determines that an unresolved loan is past its due date.
2. The system displays the loan with an Overdue status.
3. The use case continues at Step 5.
### 4b. Loan Is Lost
1. The system identifies an unresolved loan associated with a lost physical copy.
2. The system displays the loan with a Lost status.
3. The use case continues at Step 5.
### 8a. No Current Loans
1. The system determines that the member has no unresolved loans.
2. The system displays "No currently borrowed items."
3. The use case continues at Step 9.
### 9a. No Borrowing History
1. The system determines that the member has no completed loans.
2. The system displays "No borrowing history."
3. The use case continues at Step 10.
### 9b. Historical Title or Copy Has Been Retired
1. The system identifies a historical loan associated with a retired title or copy.
2. The system retrieves the preserved borrowing information.
3. The system includes the historical loan in Borrowing History.
4. The use case continues at Step 10.
### 11a. Member Does Not Request a Refresh
1. The member continues reviewing the displayed information or ends the interaction.
2. The use case continues at Step 13.
### 12a. Borrowing Information Has Changed
1. The system retrieves the updated borrowing records.
2. The system determines current loan statuses.
3. The system reapplies the established grouping and sorting rules.
4. The system presents the updated information.
5. The use case continues at Step 13.
### 3b. Borrowing Information Retrieval Fails
1. The system cannot retrieve the requested borrowing information.
2. The system displays an appropriate error message.
3. No system records are modified.
4. The user may retry the operation or end the interaction.
### 1b. Unauthorized Access
1. The system determines that the user is not authorized to view the requested borrowing information.
2. The system rejects the request and displays an appropriate message.
3. No borrowing information is disclosed.
4. The use case ends.
## Special Requirements
- Current Loans and Borrowing History must appear as separate sections.
- Both sections must remain visible when empty.
- Current loans must be ordered by due date, earliest first.
- Borrowing history must be ordered by return date, newest first.
- Current loan statuses must distinguish On Time, Overdue, and Lost.
- Unresolved lost items must remain under Current Loans.
- Historical borrowing information must remain available for retired titles and copies.
- Members must only access their own borrowing information.
- Authorized librarians may access additional administrative loan details.
- Borrowing information must be retrieved when the view is opened or manually refreshed.
- The system must not automatically refresh the information.
- Viewing borrowing information must not modify system records.
## Technology and Data Variations List

### 8a. Current Loan Information
- Members see basic borrowing information.
- Librarians additionally see loan identifiers, physical copy identifiers, and applicable financial information.
### 12a. Information Refresh
- Users may manually request updated borrowing information.
## Frequency of Occurrence
- Expected to occur regularly during normal library operations.
## Miscellaneous
- Borrowing, returning, and lost-item processing are handled through separate use cases.
- Fine and payment management are handled through separate use cases.