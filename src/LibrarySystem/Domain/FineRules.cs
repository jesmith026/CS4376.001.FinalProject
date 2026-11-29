namespace LibrarySystem.Domain;

/// <summary>Fine rules returned by LibraryPolicy.getFineRules() (SD 07.04).</summary>
public sealed record FineRules(decimal MaxFineAmount);
