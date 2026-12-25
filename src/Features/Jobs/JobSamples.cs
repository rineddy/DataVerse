using System.Globalization;

namespace DataVerse.Features.Jobs;

/// <summary>Jeu de données fictif décrit dans SPEC.md : 50 jobs sur 7 jours, dont 25 écrits et 25 générés.</summary>
internal static class JobSamples
{
    private static readonly (string Name, string Verb)[] Actions =
        [("IMPORT", "Importe"), ("COLLECT", "Collecte"), ("MERGE", "Fusionne")];

    private static readonly string[] Subjects =
    [
        "factures", "commandes", "livraisons", "stocks", "tarifs", "clients", "fournisseurs", "articles",
        "ventes", "retours", "contrats", "paiements", "budgets", "inventaires", "colis", "transports",
    ];

    private static readonly string[] Cities =
        ["Lyon", "Paris", "Lille", "Nantes", "Bordeaux", "Toulouse", "Marseille", "Rennes", "Strasbourg", "Dijon"];

    /// <summary>Éléments générés par jour, répartis de minuit à la minute indiquée. Le 23/12/2026 s'arrête avant les derniers éléments écrits.</summary>
    private static readonly (DateTime Day, int Count, int Minutes)[] GeneratedDays =
    [
        (new(2026, 12, 23), 2, 420),
        (new(2026, 12, 20), 2, 1440),
        (new(2026, 12, 19), 7, 1440),
        (new(2026, 12, 18), 7, 1440),
        (new(2026, 12, 17), 7, 1440),
    ];

    private static readonly IReadOnlyList<JobItem> Written =
    [
        // 23/12/2026 : 2 exécutés et 3 planifiés
        Executed(1, "IMPORT_TARIFS", "Importe les nouveaux tarifs des fournisseurs.", JobStatus.Running, "2026-12-23 08:30", "00:02:10", "2026-12-24 08:30"),
        Executed(2, "MERGE_CLIENTS", "Fusionne les clients modifiés dans le CRM.", JobStatus.Retry, "2026-12-23 07:15", "00:10:10", "2026-12-24 07:15"),
        Planned(3, "MERGE_STOCKS", "Fusionne les stocks de tous les entrepôts.", "2026-12-23 19:00"),
        Planned(4, "COLLECT_RELANCES", "Collecte les factures échues à relancer.", "2026-12-23 20:00"),
        Planned(5, "COLLECT_INDICATEURS", null, "2026-12-23 21:30"),

        // 22/12/2026
        Executed(6, "COLLECT_ECRITURES", "Collecte les écritures comptables du jour.", JobStatus.Success, "2026-12-22 22:00", "00:04:27", "2026-12-29 22:00"),
        Executed(7, "IMPORT_FACTURES", "Importe les factures reçues des fournisseurs.", JobStatus.Error, "2026-12-22 20:30", "00:00:35", "2026-12-29 20:30"),
        Executed(8, "COLLECT_LIVRAISONS", "Collecte l'état des livraisons en cours.", JobStatus.Success, "2026-12-22 17:30", "00:01:48", "2026-12-23 17:30"),
        Executed(9, "MERGE_VENTES", "Fusionne les ventes de tous les magasins.", JobStatus.Canceled, "2026-12-22 14:00", "01:12:05", "2026-12-29 14:00"),
        Executed(10, "IMPORT_COMMANDES", "Importe les commandes du jour.", JobStatus.Success, "2026-12-22 11:45", "00:00:12", "2026-12-23 11:45"),
        Executed(11, "MERGE_DOUBLONS", "Fusionne les fiches clients en double.", JobStatus.Success, "2026-12-22 06:20", "00:07:00", "2026-12-29 06:20"),
        Executed(12, "COLLECT_REFERENTIELS", "Collecte les tables de référence.", JobStatus.Success, "2026-12-22 01:00", "00:15:32", "2026-12-23 01:00"),

        // 21/12/2026
        Executed(13, "MERGE_ENTREPOT", "Fusionne les données du jour dans le décisionnel.", JobStatus.Success, "2026-12-21 23:00", "04:03:20", "2026-12-28 23:00"),
        Executed(14, "COLLECT_ARCHIVES", "Collecte les archives de plus de cinq ans.", JobStatus.Success, "2026-12-21 18:35", "00:22:41", "2026-12-28 18:35"),
        Executed(15, "IMPORT_TAUX_CHANGE", "Importe les taux de change du jour.", JobStatus.Success, "2026-12-21 16:10", "00:00:05", "2026-12-28 16:10"),
        Executed(16, "COLLECT_ETIQUETTES", "Collecte les étiquettes d'expédition.", JobStatus.Success, "2026-12-21 13:25", "00:00:48", "2026-12-28 13:25"),
        Executed(17, "MERGE_COMMISSIONS", "Fusionne les commissions des commerciaux.", JobStatus.Success, "2026-12-21 10:00", "00:06:15", "2026-12-28 10:00"),
        Executed(18, "MERGE_CATALOGUE", "Fusionne les nouveaux articles dans le catalogue.", JobStatus.Success, "2026-12-21 08:05", "00:03:39", "2026-12-28 08:05"),
        Executed(19, "IMPORT_POINTAGES", "Importe les pointages du personnel.", JobStatus.Success, "2026-12-21 05:30", "00:01:02", "2026-12-28 05:30"),
        Executed(20, "COLLECT_STATISTIQUES", "Collecte les statistiques des bases.", JobStatus.Success, "2026-12-21 02:00", "02:00:00", null),

        // 20/12/2026
        Executed(21, "COLLECT_SALAIRES", "Collecte les éléments variables de paie.", JobStatus.Success, "2026-12-20 21:00", "00:02:54", "2026-12-27 21:00"),
        Executed(22, "MERGE_COMMANDES", "Fusionne les commandes soldées dans l'historique.", JobStatus.Success, "2026-12-20 18:15", "00:11:27", "2026-12-27 18:15"),
        Executed(23, "IMPORT_RETOURS", "Importe les retours des magasins.", JobStatus.Success, "2026-12-20 12:40", "00:00:27", "2026-12-27 12:40"),
        Executed(24, "COLLECT_ADRESSES", null, JobStatus.Success, "2026-12-20 09:30", "00:05:18", null, isEnabled: false),
        Executed(25, "COLLECT_JOURNAUX", "Collecte les journaux techniques du mois.", JobStatus.Success, "2026-12-20 03:00", "00:00:59", "2026-12-27 03:00"),
    ];

    // Déclarée après les champs qu'elle utilise : ils sont initialisés dans l'ordre du fichier.
    public static readonly IReadOnlyList<JobItem> All = [.. Written, .. Generate()];

    private static IEnumerable<JobItem> Generate()
    {
        var number = Written.Count;
        foreach (var (day, count, minutes) in GeneratedDays)
        {
            for (var index = 0; index < count; index++)
            {
                number++;

                // 7 n'a pas de diviseur commun avec les 480 combinaisons : chaque nom est unique.
                var combination = number * 7 % (Actions.Length * Subjects.Length * Cities.Length);
                var (action, verb) = Actions[combination % Actions.Length];
                var subject = Subjects[combination / Actions.Length % Subjects.Length];
                var city = Cities[combination / (Actions.Length * Subjects.Length)];
                var runDate = day.AddMinutes(minutes * index / count + number % 5);
                yield return new JobItem
                {
                    Id = CreateId(number),
                    Name = $"{action}_{subject}_{city}".ToUpperInvariant(),
                    Description = $"{verb} les {subject} de {city}.",
                    IsEnabled = true,
                    LastStatus = JobStatus.Success,
                    LastRunDate = runDate,
                    LastRunDuration = TimeSpan.FromSeconds(5 + number * 37 % 600),
                    // Chaque jour ou chaque semaine, toujours après le dernier job exécuté.
                    NextRunDate = runDate.AddDays(day == GeneratedDays[0].Day ? 1 : 7),
                };
            }
        }
    }

    private static JobItem Executed(int number, string name, string? description, JobStatus status,
        string lastRunDate, string duration, string? nextRunDate, bool isEnabled = true) => new()
    {
        Id = CreateId(number),
        Name = name,
        Description = description,
        IsEnabled = isEnabled,
        LastStatus = status,
        LastRunDate = ParseDate(lastRunDate),
        LastRunDuration = TimeSpan.Parse(duration, CultureInfo.InvariantCulture),
        NextRunDate = nextRunDate is null ? null : ParseDate(nextRunDate),
    };

    private static JobItem Planned(int number, string name, string? description, string nextRunDate) => new()
    {
        Id = CreateId(number),
        Name = name,
        Description = description,
        IsEnabled = true,
        NextRunDate = ParseDate(nextRunDate),
    };

    private static Guid CreateId(int number) => Guid.Parse($"5f0c1a52-0000-4000-8000-{number:d12}");

    private static DateTime ParseDate(string text) =>
        DateTime.ParseExact(text, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
}
