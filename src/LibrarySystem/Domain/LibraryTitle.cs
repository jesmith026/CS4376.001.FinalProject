using LibrarySystem.Enumerations;

namespace LibrarySystem.Domain;

/// <summary>
/// DCD: LibraryTitle {titleID, name, status, /availability}, generalised by
/// Audiobook, Book and DVD. Association "copies" 1 -- 0..* PhysicalCopy.
/// </summary>
public abstract class LibraryTitle
{
    private readonly List<PhysicalCopy> _copies = [];

    protected LibraryTitle(string titleID, string name, string creator)
    {
        TitleID = titleID;
        Name = name;
        Creator = creator;
        Status = TitleStatus.Active;
    }

    public string TitleID { get; }
    public string Name { get; }

    /// <summary>Author/creator (assignment requirement 2).</summary>
    public string Creator { get; }

    public TitleStatus Status { get; private set; }

    /// <summary>Derived attribute "/availability": true when any copy is available.</summary>
    public bool Availability => _copies.Any(c => c.IsAvailable());

    public IReadOnlyList<PhysicalCopy> Copies => _copies;

    /// <summary>Polymorphism: each subclass states what kind of resource it is,
    /// which LibraryPolicy uses to pick loan periods and fine rates.</summary>
    public abstract ResourceType ResourceType { get; }

    internal void AddCopy(PhysicalCopy copy) => _copies.Add(copy);
}
