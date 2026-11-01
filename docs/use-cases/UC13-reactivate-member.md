# Use Case 13: Reactivate Member
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
### Stakeholders and Interests
- **Librarian:** Wants to remove a member's manual suspension when appropriate.
- **Member:** Wants borrowing privileges restored when all suspension conditions have been resolved.
- **Library:** Wants membership reactivation to respect outstanding suspension conditions and preserve administrative history.
### Preconditions
- The librarian is authenticated and authorized to manage membership statuses.
- The member account exists.
- The member has an active manual suspension.
### Success Guarantee
- The member's manual suspension is removed.
- The system records the responsible librarian and removal date.
- The original suspension history is preserved.
- The member's effective membership status reflects any remaining suspension conditions.
- The member is notified if their membership becomes Active.
### Minimal Guarantee
- Invalid requests do not modify membership records.
- Failed operations do not remove existing suspension conditions.
- Historical suspension information is preserved.
- The system informs the librarian when reactivation cannot be completed.
## Main Success Scenario
1. The librarian requests to reactivate a member.
2. The system requests the member's identifier.
3. The librarian identifies the member.
4. The system retrieves the member's account and current suspension information.
5. The system presents the member's manual suspension information.
6. The librarian requests removal of the manual suspension.
7. The system validates the request.
8. The system removes the manual suspension condition.
9. The system records the responsible librarian and removal date while preserving the original suspension history.
10. The system determines that no other suspension conditions remain.
11. The system changes the member's effective membership status to Active.
12. The system confirms successful reactivation.
13. The system sends the member an email notification confirming that their membership is Active.
14. The use case ends.
## Extensions
### 3a. Member Account Not Found
1. The system cannot locate the specified member account.
2. The system informs the librarian that the member was not found.
3. The librarian may identify another member or end the interaction.
4. No records are modified.
### 4a. No Manual Suspension Exists
1. The system determines that the member has no active manual suspension.
2. The system informs the librarian that there is no manual suspension to remove.
3. No membership records are modified.
4. The use case ends.
### 6a. Librarian Cancels Reactivation
1. The librarian cancels the request before the manual suspension is removed.
2. The system discards the proposed action.
3. The existing suspension conditions remain unchanged.
4. The use case ends.
### 8a. Suspension Removal Fails
1. The system cannot complete removal of the manual suspension.
2. The system prevents incomplete or inconsistent updates.
3. The manual suspension remains in effect.
4. The system informs the librarian that the operation failed.
5. The use case ends.
### 10a. Automatic Suspension Condition Remains
1. The system determines that an automatic suspension condition remains active.
2. The system preserves the successful removal of the manual suspension.
3. The member's effective membership status remains Suspended.
4. The system informs the librarian that the manual suspension was removed but borrowing privileges remain suspended.
5. No reactivation notification is sent.
6. The use case ends.
### 13a. Reactivation Notification Fails
1. The system cannot deliver the reactivation notification.
2. The member's Active status remains valid.
3. The system reports the notification failure.
4. The use case ends.
### 1a. Unauthorized Reactivation Request
1. The system determines that the user is not authorized to remove manual suspensions.
2. The system rejects the request.
3. No membership records are modified.
4. The use case ends.
## Special Requirements
- Only authorized librarians may remove manual suspensions.
- Removing a manual suspension does not require a reason.
- The system must record the responsible librarian and removal date.
- The original suspension reason and historical record must be preserved.
- Manual and automatic suspension conditions must remain independent.
- Removing a manual suspension must not remove an automatic suspension.
- Membership status becomes Active only when no suspension conditions remain.
- Successful removal of a manual suspension must remain valid even when another suspension condition remains.
- The member must receive an email notification when their effective membership status changes to Active.
- No reactivation notification is required if the membership remains Suspended.
- Notification failures must not reverse successful reactivation.
- Invalid or failed operations must not modify existing suspension conditions.
## Technology and Data Variations List
## Frequency of Occurrence
- Expected to occur periodically when librarians remove administrative suspensions.
## Miscellaneous
- Reactivation removes manual suspension conditions.
- Automatic suspension conditions are resolved according to the established overdue policy.
- A member may remain Suspended after successful removal of a manual suspension.
- Manual suspension is handled through UC-12: Suspend Member.