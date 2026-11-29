using LibrarySystem.Enumerations;

namespace LibrarySystem.Domain;

public sealed class Audiobook(string titleID, string name, string creator)
    : LibraryTitle(titleID, name, creator)
{
    public override ResourceType ResourceType => ResourceType.Audiobook;
}
