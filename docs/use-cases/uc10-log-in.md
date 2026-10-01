# UC10: Log In

| | |
|---|---|
| **Scope** | Library Management System |
| **Level** | Subfunction |
| **Primary Actor** | Member (including Librarian) |
| **Detail** | Brief |

## Brief Description

A Member enters their member ID and password. The system verifies the credentials, determines whether the user has the Librarian role, and starts a session. Every other use case requires a session. Logging out ends the session.

## Why This Is a Subfunction

Log In fails Larman's Boss Test: "I logged in" is not a goal that matters to the library. It is listed because every user-goal use case depends on it and because it is where roles are determined, which controls who can perform Manage Members (UC8) and Manage Catalog (UC9).

## Extensions

- **Invalid credentials:** System shows one generic message that does not say whether the ID or the password was wrong. Nothing else changes.
- **Closed account:** System refuses the login.

## Notes

- Authentication is designed but **not implemented**. The partial implementation starts with an already-authenticated user.
- Passwords are never stored in plain text (design requirement only).
