using DataVerse.Shared;

namespace DataVerse.Features.Logs;

/// <summary>Libellé, icône et couleur de chaque statut.</summary>
internal static class LogStatusDisplay
{
    public static string ToLabel(this LogStatus status) => status switch
    {
        LogStatus.Success => "Succès",
        LogStatus.Warning => "Alerte",
        LogStatus.Error => "Erreur",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    public static string ToShape(this LogStatus status) => status switch
    {
        LogStatus.Success => IconShapes.Success,
        LogStatus.Error => IconShapes.Error,
        LogStatus.Warning => IconShapes.Warning,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    public static string ToColorClass(this LogStatus status) => status switch
    {
        LogStatus.Success => "status-success",
        LogStatus.Error => "status-error",
        LogStatus.Warning => "status-warning",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };
}
