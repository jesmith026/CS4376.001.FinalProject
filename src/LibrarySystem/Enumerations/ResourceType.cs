namespace LibrarySystem.Enumerations;

// Used as the "resourceType" parameter of LibraryPolicy.calculateDueDate/getDailyFineRate.
// One value per LibraryTitle subclass (Book, Audiobook, DVD).
public enum ResourceType { Book, Audiobook, DVD }
