namespace DataVerse.Features.Jobs;

/// <summary>Formats de « Formatage des durées » dans SPEC.md.</summary>
internal static class DurationFormats
{
    /// <summary>Exemple : <c>11:00:01</c>. Les heures dépassent 24 si besoin.</summary>
    public static string ToDurationText(this TimeSpan duration) =>
        $"{(int)duration.TotalHours:00}:{duration.Minutes:00}:{duration.Seconds:00}";

    /// <summary>Exemples : <c>4H 3min</c>, <c>10min 10s</c>, <c>5s</c>.</summary>
    public static string ToHumanizedText(this TimeSpan duration)
    {
        var hours = (int)duration.TotalHours;
        return (hours, duration.Minutes, duration.Seconds) switch
        {
            ( > 0, 0, _) => $"{hours}H",
            ( > 0, var minutes, _) => $"{hours}H {minutes}min",
            (_, 0, var seconds) => $"{seconds}s",
            (_, var minutes, 0) => $"{minutes}min",
            (_, var minutes, var seconds) => $"{minutes}min {seconds}s",
        };
    }
}
