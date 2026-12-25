using DataVerse.Shared;

namespace DataVerse.Features.Jobs;

/// <summary>Libellé, icône et couleur de chaque statut.</summary>
internal static class JobStatusDisplay
{
    public static string ToLabel(this JobStatus status) => status switch
    {
        JobStatus.Running => "En cours",
        JobStatus.Success => "Succès",
        JobStatus.Error => "Erreur",
        JobStatus.Retry => "Nouvel essai",
        JobStatus.Canceled => "Annulé",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    public static string ToShape(this JobStatus status) => status switch
    {
        JobStatus.Running or JobStatus.Retry => IconShapes.Spinner,
        JobStatus.Success => IconShapes.Success,
        JobStatus.Error => IconShapes.Error,
        JobStatus.Canceled => IconShapes.Canceled,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    public static string ToColorClass(this JobStatus status) => status switch
    {
        JobStatus.Running => "status-running",
        JobStatus.Success => "status-success",
        JobStatus.Error => "status-error",
        JobStatus.Retry or JobStatus.Canceled => "status-warning",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };
}
