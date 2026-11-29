using LibrarySystem.Domain;

namespace LibrarySystem.Application;

/// <summary>DCD: CheckoutResult. "successful loans" 0..*, "failures" 0..* CheckoutFailure.</summary>
public class CheckoutResult
{
    private readonly List<Loan> _successes = [];
    private readonly List<CheckoutFailure> _failures = [];

    public IReadOnlyList<Loan> Successes => _successes;
    public IReadOnlyList<CheckoutFailure> Failures => _failures;

    public void AddSuccess(Loan loan) => _successes.Add(loan);
    public void AddFailure(PhysicalCopy copy, string reason) => _failures.Add(new CheckoutFailure(copy, reason));
}
