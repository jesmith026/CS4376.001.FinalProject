using LibrarySystem.Domain;

namespace LibrarySystem.Infrastructure;

public sealed class InMemoryLibraryTitleRepository : ILibraryTitleRepository
{
    private readonly Dictionary<string, LibraryTitle> _titles = new(StringComparer.OrdinalIgnoreCase);

    public LibraryTitle? FindById(string titleID) => _titles.GetValueOrDefault(titleID);
    public void Add(LibraryTitle title) => _titles[title.TitleID] = title;
    public void Save(LibraryTitle title) => _titles[title.TitleID] = title;
    public IReadOnlyList<LibraryTitle> FindAll() => [.. _titles.Values];
}
