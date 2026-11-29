using LibrarySystem.Domain;

namespace LibrarySystem.Infrastructure;

public sealed class InMemoryPhysicalCopyRepository : IPhysicalCopyRepository
{
    private readonly Dictionary<string, PhysicalCopy> _copies = new(StringComparer.OrdinalIgnoreCase);

    public void Add(PhysicalCopy copy) => _copies[copy.CopyID] = copy;
    public PhysicalCopy? FindById(string copyID) => _copies.GetValueOrDefault(copyID);
    public IReadOnlyList<PhysicalCopy> FindCopiesForTitle(LibraryTitle title) =>
        [.. _copies.Values.Where(c => c.Title == title)];
    public IReadOnlyList<PhysicalCopy> FindAll() => [.. _copies.Values];
}
