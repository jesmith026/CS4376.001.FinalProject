# Use Case 12: Suspend Member
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
### Stakeholders and Interests
- **Librarian:** Wants to suspend a member's borrowing privileges for an administrative reason.
- **Member:** Wants to be informed of the suspension and its reason.
- **Library:** Wants administrative restrictions enforced consistently while preserving membership and borrowing records.
### Preconditions
- The librarian is authenticated and authorized to suspend memberships.
- The member account exists.
### Success Guarantee
- A manual suspension is recorded for the member.
- The member's effective membership status is Suspended.
- Existing borrowing records and due dates remain unchanged.
- Any active reservation holds are released.
- The member is notified of the suspension.
### Minimal Guarantee
- Invalid suspension requests do not modify membership records.
- Failed operations do not leave inconsistent membership or reservation records.
- Existing loans and historical records are preserved.
## Main Success Scenario
1. The librarian requests to suspend a member.
2. The system requests the member's identifier.
3. The librarian identifies the member.
4. The system retrieves the member's account and current suspension information.
5. The system presents the member's information and current membership status.
6. The librarian requests a manual suspension and provides a reason.
7. The system validates the suspension request.
8. The system records the manual suspension, reason, responsible librarian, and suspension date.
9. The system determines the member's effective membership status as Suspended.
10. The system releases any active reservation holds associated with the member.
11. The system confirms the successful suspension.
12. The system sends the member an email notification containing the suspension reason.
13. The system initiates reassignment of released physical copies according to the reservation policy.
14. The use case ends.
## Extensions
### 3a. Member Account Not Found
1. The system cannot locate the specified member account.
2. The system informs the librarian that the member was not found.
3. The librarian may identify another member or end the interaction.
4. No records are modified.
### 4a. Member Is Already Manually Suspended
1. The system determines that the member already has an active manual suspension.
2. The system informs the librarian that the member is already manually suspended.
3. The existing suspension remains unchanged.
4. The use case ends.
### 6a. Suspension Reason Not Provided
1. The librarian does not provide a suspension reason.
2. The system rejects the request and explains that a reason is required.
3. The librarian may provide a reason or cancel the operation.
4. If a reason is provided, the use case resumes at Step 7.
5. Otherwise, the use case ends without modifying membership information.
### 6b. Librarian Cancels Suspension
1. The librarian cancels the request before the suspension is completed.
2. The system discards the proposed action.
3. The member's existing suspension conditions remain unchanged.
4. The use case ends.
### 8a. Suspension Operation Fails
1. The system cannot complete the suspension operation.
2. The system prevents inconsistent membership and reservation updates.
3. The member's previous suspension conditions remain unchanged.
4. The system informs the librarian that the operation failed.
5. The use case ends.
### 9a. Member Is Already Automatically Suspended
1. The system identifies an existing automatic suspension condition.
2. The system records the manual suspension independently.
3. The member's effective status remains Suspended.
4. The system preserves both suspension conditions.
5. The use case continues at Step 10.
### 10a. Member Has No Active Reservation Holds
1. The system determines that the member has no active reservation holds.
2. No hold-release action is necessary.
3. The use case continues at Step 11.
### 12a. Notification Delivery Fails
1. The system cannot deliver the suspension notification.
2. The completed suspension remains valid.
3. The system reports the notification failure.
4. The use case continues at Step 13.
### 13a. Reservation Reassignment Fails
1. The system cannot complete reassignment of a released copy.
2. The completed suspension remains valid.
3. The affected copy remains unavailable for general borrowing until reservation processing succeeds.
4. The system reports the reassignment failure.
5. The use case ends.
### 1a. Unauthorized Suspension Request
1. The system determines that the user is not authorized to suspend memberships.
2. The system rejects the request.
3. No membership records are modified.
4. The use case ends.
## Special Requirements
- Only authorized librarians may manually suspend members.
- Manual suspensions require a reason.
- The system must record the suspension reason, responsible librarian, and suspension date.
- Manual and automatic suspension conditions must remain independent.
- Suspended members cannot borrow items or create new reservations.
- Existing loans and their original due dates must remain unchanged.
- Suspension must not automatically classify borrowed items as lost.
- Active reservation holds must be released when the member becomes suspended.
- Affected reservations must retain their original timestamps and priorities.
- Released copies must be offered to the next eligible reservations.
- The member must receive an email notification containing the manual suspension reason.
- Notification failures must not reverse a completed suspension.
- Invalid or failed suspension operations must not leave inconsistent records.
## Technology and Data Variations List
## Frequency of Occurrence
- Expected to occur periodically when administrative suspension is necessary.
## Miscellaneous
- Automatic suspension is governed by the configured overdue policy.
- Removing a manual suspension is handled through UC-13: Reactivate Member.