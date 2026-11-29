namespace LibrarySystem.Domain;

/// <summary>DCD: Librarian {ID, name}.</summary>
public class Librarian(string id, string name)
{
    public string ID { get; } = id;
    public string Name { get; } = name;

    public override string ToString() => $"{ID} ({Name})";
}
