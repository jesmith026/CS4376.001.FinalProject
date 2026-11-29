using LibrarySystem.Domain;
using LibrarySystem.Enumerations;

namespace LibrarySystem.Application;

/// <summary>Details returned by ProposedCheckin.getReturnDetails(): copy, loan, condition, returnDate.</summary>
public sealed record ReturnDetails(PhysicalCopy Copy, Loan Loan, CopyCondition Condition, DateTime ReturnDate);
