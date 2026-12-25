namespace DataVerse.Shared;

/// <summary>Une liste lue dans la source, et l'heure de cette lecture.</summary>
public sealed record SyncedList<T>(IReadOnlyList<T> Items, DateTime SyncDate);
