namespace LibrarySystem.Domain;

/// <summary>Ambient access point (Singleton) for the active clock.</summary>
public static class LibraryClock
{
    public static IClock Current { get; set; } = new SystemClock();
}
