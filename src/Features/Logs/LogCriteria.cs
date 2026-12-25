using System.Globalization;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.WebUtilities;

namespace DataVerse.Features.Logs;

/// <summary>Critères de filtrage des logs, écrits dans l'adresse de la page.</summary>
public sealed record LogCriteria
{
    private const string NoStatus = "none";
    private const string DayFormat = "yyyy-MM-dd";

    /// <summary>Statuts proposés dans le filtre ; <c>null</c> signifie « Sans statut ».</summary>
    public static readonly IReadOnlyList<LogStatus?> AllStatuses = [.. Enum.GetValues<LogStatus>(), null];

    private readonly string[] _tokens = [];

    /// <summary>Mots séparés par des espaces, tous cherchés dans l'application, le composant et le commentaire.</summary>
    public string Text
    {
        get;
        init
        {
            field = value;
            _tokens = value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        }
    } = "";

    public IReadOnlyList<LogStatus?> Statuses { get; init; } = [];
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }

    public bool IsMatch(LogItem log) =>
        _tokens.All(token => Contains(log.NomApplication, token) || Contains(log.NomComposant, token) || Contains(log.Commentaire, token))
        && (Statuses.Count == 0 || Statuses.Contains(log.Statut))
        && IsPeriodMatch(log.DateTraitement);

    public LogCriteria ToggleStatus(LogStatus? status) => this with
    {
        Statuses = [.. AllStatuses.Where(item => Statuses.Contains(item) != (item == status))],
    };

    /// <summary>Lit les critères d'une adresse. Une valeur incorrecte est ignorée.</summary>
    public static LogCriteria FromAddress(string address)
    {
        var query = QueryHelpers.ParseQuery(new Uri(address).Query);
        var statuses = query.GetValueOrDefault("status");
        var from = ParseDay(query.GetValueOrDefault("from"));
        var to = ParseDay(query.GetValueOrDefault("to"));
        return new LogCriteria
        {
            Text = query.GetValueOrDefault("text").FirstOrDefault() ?? "",
            Statuses = [.. AllStatuses.Where(status => statuses.Contains(ToQueryValue(status)))],
            From = from > to ? to : from,
            To = from > to ? from : to,
        };
    }

    /// <summary>Écrit les critères à ajouter à une adresse, avec le <c>?</c>, ou un texte vide.</summary>
    public string ToQuery()
    {
        var query = new QueryBuilder();
        if (Text.Length > 0)
        {
            query.Add("text", Text);
        }

        foreach (var status in Statuses)
        {
            query.Add("status", ToQueryValue(status));
        }

        if (From is { } from)
        {
            query.Add("from", from.ToString(DayFormat, CultureInfo.InvariantCulture));
        }

        if (To is { } to)
        {
            query.Add("to", to.ToString(DayFormat, CultureInfo.InvariantCulture));
        }

        return query.ToString();
    }

    private static bool Contains(string value, string token) =>
        CultureInfo.InvariantCulture.CompareInfo.IndexOf(
            value, token, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    private bool IsPeriodMatch(DateTime date)
    {
        var day = DateOnly.FromDateTime(date);
        return (From is null || day >= From) && (To is null || day <= To);
    }

    private static string ToQueryValue(LogStatus? status) => status?.ToString().ToLowerInvariant() ?? NoStatus;

    private static DateOnly? ParseDay(string? text) =>
        DateOnly.TryParseExact(text, DayFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
}
