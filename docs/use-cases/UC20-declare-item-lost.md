# Use Case 20: Declare Item Lost
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Librarian
### Stakeholders and Interests
- **Librarian:** Wants to accurately record physical copies that have been lost.
- **Member:** Wants to be charged only when responsible for a lost borrowed item.
- **Library:** Wants accurate circulation records, appropriate replacement charges, and consistent reservation management.
### Preconditions
- The librarian is authenticated and authorized to manage physical copies.
- The physical copy exists and has not already been declared Lost or removed from circulation.
### Success Guarantee
- The selected physical copy is recorded as Lost.
- The copy is no longer eligible for circulation.
- If the copy is borrowed, the appropriate replacement charge is assessed.
- If the copy is not borrowed, no member is charged.
- Affected reservation holds and outstanding reservations are handled according to established policies.
- Existing borrowing and historical records are preserved.
### Minimal Guarantee
- Unconfirmed lost-item declarations do not modify system records.
- Invalid or failed operations do not leave inconsistent circulation, financial, or reservation records.
- Existing loans and historical information remain intact.
- The system informs the librarian when the operation cannot be completed.
## Main Success Scenario
1. The librarian requests to declare a physical copy Lost.
2. The system requests the copy's identifier.
3. The librarian identifies the physical copy.
4. The system retrieves the copy and its current circulation information.
5. The system verifies that the copy is eligible to be declared Lost.
6. The system determines whether the copy has an active loan.
7. The system determines whether outstanding reservations will be affected.
8. The system presents the copy information, applicable replacement charge, and reservation consequences.
9. The librarian confirms the lost-item declaration.
10. The system records the physical copy as Lost.
11. If the copy has an active loan, the system assesses the applicable replacement charge.
12. The system processes affected reservation holds and outstanding reservations.
13. The system confirms that the physical copy has been declared Lost.
14. The use case ends.
## Extensions
### 3a. Physical Copy Not Found
1. The system cannot locate the specified physical copy.
2. The system informs the librarian that the copy was not found.
3. The librarian may identify another copy or end the interaction.
4. No records are modified.
### 5a. Physical Copy Is Already Lost
1. The system determines that the copy is already classified as Lost.
2. The system informs the librarian that the copy has already been declared Lost.
3. No additional replacement charge is generated.
4. The existing loan and copy records remain unchanged.
5. The use case ends.
### 5b. Physical Copy Has Been Removed
1. The system determines that the copy has already been removed from circulation.
2. The system rejects the lost-item declaration.
3. The system informs the librarian that the copy is no longer active.
4. No records are modified.
5. The use case ends.
### 6a. Physical Copy Is Not Borrowed
1. The system determines that the physical copy has no active loan.
2. The system identifies that no member is financially responsible for the loss.
3. The system does not assess a replacement charge.
4. The use case continues at Step 7.
### 6b. Physical Copy Is Borrowed
1. The system identifies the active loan and associated member.
2. The system determines the title's current replacement cost.
3. The system identifies the replacement charge that will be assessed.
4. The use case continues at Step 7.
### 7a. Physical Copy Has an Active Reservation Hold
1. The system identifies an active hold associated with the physical copy.
2. The system determines that the hold must be released.
3. The system identifies whether other active copies remain.
4. The use case continues at Step 8.
### 9a. Librarian Cancels Declaration
1. The librarian declines confirmation or cancels the request.
2. The system discards the proposed declaration.
3. The physical copy retains its existing circulation status.
4. Existing loans, charges, and reservations remain unchanged.
5. The use case ends.
### 10a. Lost-Item Declaration Fails
1. The system encounters an error while processing the declaration.
2. The system prevents partial or inconsistent circulation, financial, and reservation updates.
3. The physical copy retains its previous status.
4. Existing loans, charges, and reservations remain unchanged.
5. The system informs the librarian that the operation failed.
6. The librarian may retry or end the interaction.
### 11a. No Active Loan Exists
1. The system determines that the lost copy has no active loan.
2. No replacement charge is generated.
3. The use case continues at Step 12.
### 12a. Other Active Copies Remain
1. The system determines that other active copies of the title remain.
2. Outstanding title-level reservations remain active.
3. Any hold associated with the lost copy is released.
4. The affected reservation retains its original timestamp and priority.
5. The use case continues at Step 13.
### 12b. Final Active Copy Is Lost
1. The system determines that no other active copies remain.
2. The system cancels outstanding reservations associated with the title.
3. The system preserves the canceled reservation records.
4. The system initiates administrative cancellation notifications for affected members.
5. The associated library title remains active but is excluded from the member-facing catalog.
6. The use case continues at Step 13.
### 12c. Reservation Processing Fails
1. The system cannot complete the required reservation updates.
2. The system prevents inconsistent circulation and reservation records.
3. The system reports that the lost-item declaration could not be completed consistently.
4. The use case ends without partially applying the declaration.
### 13a. Reservation Notification Fails
1. The system cannot deliver one or more reservation cancellation notifications.
2. The completed lost-item declaration remains valid.
3. Affected reservations remain canceled.
4. The system reports the notification failure as appropriate.
5. The use case ends.
### 1a. Unauthorized Lost-Item Declaration
1. The system determines that the user is not authorized to declare physical copies Lost.
2. The system rejects the request.
3. No circulation or financial records are modified.
4. The use case ends.
## Special Requirements
- Only authenticated, authorized librarians may declare physical copies Lost.
- Borrowed and unborrowed physical copies may be declared Lost.
- Lost copies must not be eligible for borrowing or reservation assignment.
- Borrowed lost copies must generate replacement charges associated with the responsible member.
- Unborrowed lost copies must not generate member replacement charges.
- Replacement charges must take the place of applicable overdue fines while a borrowed item is classified as Lost.
- Lost-item declarations must preserve borrowing and historical records.
- Active reservation holds associated with lost copies must be released.
- Declaring the final active copy Lost must cancel outstanding reservations for the associated title.
- Administrative reservation cancellations must generate email notifications.
- Notification failures must not reverse completed lost-item updates.
## Technology and Data Variations List
### 3a. Physical Copy Identification
- The librarian may identify the physical copy by scanning or manually entering its unique identifier.
### 7a. Reservation Information
- The copy may have an active hold or no associated hold.
- The associated title may have other active copies or no remaining active copies after the declaration.
## Frequency of Occurrence
- Expected to occur occasionally when borrowed items or library-owned copies are reported missing.
## Miscellaneous
- This use case records physical copies as Lost but does not process replacement payments.
- Replacement payments are handled through UC-09: Pay Charges.
- Recovery of previously lost items is handled through a separate use case.
- Damage assessment is handled through Return Item and physical copy management.
		- Physical copy removal is handled through UC-19: Remove Physical Copy.