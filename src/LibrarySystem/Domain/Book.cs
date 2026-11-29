using LibrarySystem.Enumerations;

namespace LibrarySystem.Domain;

public sealed class Book(string titleID, string name, string creator)
    : LibraryTitle(titleID, name, creator)
{
    public override ResourceType ResourceType => ResourceType.Book;
}
