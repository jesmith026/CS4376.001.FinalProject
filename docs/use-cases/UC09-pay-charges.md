# Use Case 9: Pay Charges
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Member
**Supporting Actors:** Librarian, External Payment Service
### Stakeholders and Interests
- **Member:** Wants to pay outstanding charges securely and receive confirmation that payment was successful.
- **Librarian:** Wants to assist members with payments and verify that charges have been resolved.
- **Library:** Wants accurate financial records and reliable payment processing.
- **External Payment Service:** Processes electronic payments and reports their outcomes.
### Preconditions
- The user is authenticated.
- The member has at least one outstanding charge.
- The user is authorized to initiate payment for the member's charges.
### Success Guarantee
- The selected charges are paid in full.
- The system records the successful payment.
- The selected charges are marked as resolved.
- The member's outstanding balance reflects the completed payment.
- The system displays payment confirmation and initiates an email receipt.
### Minimal Guarantee
- Unsuccessful or unconfirmed payments do not resolve outstanding charges.
- The system prevents duplicate payments.
- Failed payment attempts do not produce inconsistent financial records.
- The system informs the user when payment cannot be completed.
## Main Success Scenario
1. The member requests to pay outstanding charges.
2. The system retrieves and displays the member's outstanding charges.
3. The member selects one or more charges to pay.
4. The system determines the current amount owed for each selected charge.
5. The system presents the combined payment total.
6. The member confirms the payment.
7. The system requests payment processing through the external payment service.
8. The external payment service confirms successful payment.
9. The system records the payment and marks the selected charges as resolved.
10. The system updates the member's outstanding balance.
11. The system displays confirmation of the successful payment and amount paid.
12. The system sends an email receipt to the member's registered email address.
13. The use case ends.
## Extensions
### 1a. Librarian Initiates Payment on Behalf of a Member
1. An authenticated librarian initiates payment for a member.
2. The system requests the member's identifier.
3. The librarian identifies the member.
4. The system retrieves the member's outstanding charges.
5. The use case continues at Step 3.
### 2a. Member Has No Outstanding Charges
1. The system determines that the member has no outstanding charges.
2. The system informs the user that no payment is required.
3. The use case ends.
### 3a. No Charges Selected
1. The member does not select any charges.
2. The system does not initiate a payment.
3. The member may select charges or end the interaction.
### 4a. Selected Charge Amount Changes
1. The system determines that the amount owed has changed before payment.
2. The system recalculates the amount owed.
3. The system presents the updated payment total.
4. The member reviews and confirms the revised amount.
5. The use case continues at Step 7.
### 6a. Member Cancels Payment
1. The member cancels the payment before processing.
2. The system does not initiate the payment.
3. Outstanding charges remain unchanged.
4. The use case ends.
### 8a. Payment Is Rejected
1. The external payment service rejects the payment.
2. The system informs the user that payment was unsuccessful.
3. The selected charges remain outstanding.
4. The member may retry the payment or end the interaction.
### 8b. Payment Outcome Is Uncertain
1. The system cannot determine whether the external payment succeeded.
2. The system attempts to verify the payment outcome.
3. If success is confirmed, the use case continues at Step 9.
4. If failure is confirmed, the use case follows Extension 8a.
5. If the outcome remains uncertain, the system informs the user that payment verification is pending.
6. The system prevents another payment attempt that could duplicate the original payment.
7. The selected charges remain unresolved until payment success is confirmed.
### 9a. Payment Recording Fails
1. The system cannot complete the required financial record updates.
2. The system does not mark the selected charges as resolved without a consistent payment record.
3. The system reports that payment confirmation requires resolution.
4. The payment outcome must be reconciled before another payment is permitted.
### 12a. Email Receipt Delivery Fails
1. The system cannot deliver the email receipt.
2. The successful payment and resolved charges remain unchanged.
3. The payment remains available in the member's payment history.
4. The use case ends.
### 1b. Unauthorized Payment Request
1. The system determines that the user is not authorized to initiate payment for the selected member.
2. The system rejects the request.
3. No payment is initiated.
4. The use case ends.
## Special Requirements
- Members may pay their own outstanding charges.
- Authorized librarians may initiate payments on behalf of members.
- Payments must be processed electronically through an external payment service.
- Cash payments and manually recorded payments are not supported.
- Members may select one or more outstanding charges for payment.
- Each selected charge must be paid in full.
- Partial payments are not accepted.
- The system must determine current charge amounts before payment.
- Overdue fines must reflect the applicable current calculations.
- A payment must not proceed for an outdated amount without renewed confirmation.
- Charges must not be marked resolved until successful payment is confirmed.
- The system must prevent duplicate payments.
- Successful payments must be recorded and retained in payment history.
- Financial records must remain consistent when payment processing fails.
- The system must display confirmation of successful payments.
- The system must send an email receipt following successful payment.
- Email delivery failures must not reverse successful payments.
## Technology and Data Variations List
### 1a. Member Identification
- Members are identified through their authenticated sessions.
- Librarians identify members using membership identifiers.
### 3a. Charge Selection
- The member may select one outstanding charge or multiple outstanding charges.
- The full outstanding amount of every selected charge is included in the payment total.
### 7a. Electronic Payment Processing
- Electronic payments are processed through an external payment service.
- The library system receives the payment outcome from that service.
## Frequency of Occurrence
- Expected to occur periodically during normal library operations.
## Miscellaneous
- Outstanding charges and payment history are viewed through UC-08: View Member Account.
- Fine assessment, lost-item processing, and damage assessment are governed by their respective use cases and business rules.
- Technical payment integration and transaction mechanisms will be addressed during system design.