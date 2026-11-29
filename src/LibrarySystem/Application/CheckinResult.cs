using LibrarySystem.Domain;

namespace LibrarySystem.Application;

/// <summary>DCD: CheckinResult. "completed loans" 0..*, "failures" 0..* CheckinFailure.</summary>
public class CheckinResult
{
    private readonly List<Loan> _successes = [];
    private readonly List<CheckinFailure> _failures = [];

    public IReadOnlyList<Loan> Successes => _successes;
    public IReadOnlyList<CheckinFailure> Failures => _failures;

    public void AddSuccess(Loan loan) => _successes.Add(loan);
    public void AddFailure(PhysicalCopy copy, string reason) => _failures.Add(new CheckinFailure(copy, reason));
}
