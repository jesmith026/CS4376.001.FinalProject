using LibrarySystem.Domain;

namespace LibrarySystem.Infrastructure;

public interface ILibraryTitleRepository
{
    LibraryTitle? FindById(string titleID);
    void Add(LibraryTitle title);
    void Save(LibraryTitle title);
    IReadOnlyList<LibraryTitle> FindAll();
}
