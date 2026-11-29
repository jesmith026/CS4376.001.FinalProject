namespace LibrarySystem.Domain;

public sealed class SimulatedClock(DateTime start) : IClock
{
    public DateTime Now { get; private set; } = start;
    public DateTime Today => Now.Date;

    public void SetDate(DateTime date) => Now = date.Date + Now.TimeOfDay;

    public void AdvanceDays(int days) => Now = Now.AddDays(days);
}
