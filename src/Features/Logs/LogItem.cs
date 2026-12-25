namespace DataVerse.Features.Logs;

/// <summary>La trace d'un composant lors d'une exécution. Noms des champs imposés par SPEC.md.</summary>
public sealed record LogItem
{
    public required int CodeExecution { get; init; }
    public required string NomApplication { get; init; }
    public required string NomComposant { get; init; }
    public required DateTime DateTraitement { get; init; }
    public LogStatus? Statut { get; init; }
    public required string Commentaire { get; init; }
}

public enum LogStatus
{
    Success,
    Warning,
    Error,
}
