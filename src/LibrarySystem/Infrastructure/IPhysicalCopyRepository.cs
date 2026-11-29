using LibrarySystem.Domain;

namespace LibrarySystem.Infrastructure;

public interface IPhysicalCopyRepository
{
    void Add(PhysicalCopy copy);
    PhysicalCopy? FindById(string copyID);
    IReadOnlyList<PhysicalCopy> FindCopiesForTitle(LibraryTitle title);
    IReadOnlyList<PhysicalCopy> FindAll();
}
