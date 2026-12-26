using System.Globalization;

namespace DataVerse.Shared;

/// <summary>Formats de « Formatage des dates » dans SPEC.md.</summary>
public static class DateFormats
{
    public static string ToDateText(this DateTime date) =>
        date.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    public static string ToDayOnlyText(this DateOnly day) =>
        day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static string ToTimeOnlyText(this DateTime date) =>
        date.ToString("HH:mm", CultureInfo.InvariantCulture);
}
