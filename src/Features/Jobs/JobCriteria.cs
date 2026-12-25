using System.Globalization;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.WebUtilities;

namespace DataVerse.Features.Jobs;

/// <summary>Critères de filtrage des jobs, écrits dans l'adresse de la page.</summary>
public sealed record JobCriteria
{
    private const string NoStatus = "none";
    private const string DayFormat = "yyyy-MM-dd";

    /// <summary>Statuts proposés dans le filtre ; <c>null</c> signifie « Sans statut ».</summary>
    public static readonly IReadOnlyList<JobStatus?> AllStatuses = [.. Enum.GetValues<JobStatus>(), null];

    public string Name { get; init; } = "";
    public IReadOnlyList<JobStatus?> Statuses { get; init; } = [];
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }

    public bool IsMatch(JobItem job) =>
        IsNameMatch(job.Name)
        && (Statuses.Count == 0 || Statuses.Contains(job.LastStatus))
        && IsPeriodMatch(job.LastRunDate);

    public JobCriteria ToggleStatus(JobStatus? status) => this with
    {
        Statuses = [.. AllStatuses.Where(item => Statuses.Contains(item) != (item == status))],
    };

    /// <summary>Lit les critères d'une adresse. Une valeur incorrecte est ignorée.</summary>
    public static JobCriteria FromAddress(string address)
    {
        var query = QueryHelpers.ParseQuery(new Uri(address).Query);
        var statuses = query.GetValueOrDefault("status");
        var from = ParseDay(query.GetValueOrDefault("from"));
        var to = ParseDay(query.GetValueOrDefault("to"));
        return new JobCriteria
        {
            Name = query.GetValueOrDefault("name").FirstOrDefault() ?? "",
            Statuses = [.. AllStatuses.Where(status => statuses.Contains(ToQueryValue(status)))],
            From = from > to ? to : from,
            To = from > to ? from : to,
        };
    }

    /// <summary>Écrit les critères à ajouter à une adresse, avec le <c>?</c>, ou un texte vide.</summary>
    public string ToQuery()
    {
        var query = new QueryBuilder();
        if (Name.Length > 0)
        {
            query.Add("name", Name);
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

    private bool IsNameMatch(string name) =>
        Name.Length == 0
        || CultureInfo.InvariantCulture.CompareInfo.IndexOf(
            name, Name, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    private bool IsPeriodMatch(DateTime? date)
    {
        if (From is null && To is null)
        {
            return true;
        }

        if (date is null)
        {
            return false;
        }

        var day = DateOnly.FromDateTime(date.Value);
        return (From is null || day >= From) && (To is null || day <= To);
    }

    private static string ToQueryValue(JobStatus? status) => status?.ToString().ToLowerInvariant() ?? NoStatus;

    private static DateOnly? ParseDay(string? text) =>
        DateOnly.TryParseExact(text, DayFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
}
