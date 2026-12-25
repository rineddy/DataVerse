using System.Globalization;

namespace DataVerse.Features.Logs;

/// <summary>Jeu de données fictif décrit dans SPEC.md : 500 logs sur 7 jours, dont 25 écrits et 475 générés.</summary>
internal static class LogSamples
{
    private static readonly string[] Applications = ["ZEPHI", "MOOR", "FUNJOB", "SENTO"];

    private static readonly string[] Subjects =
        ["factures", "commandes", "livraisons", "stocks", "tarifs", "clients", "articles", "ventes", "retours"];

    /// <summary>Éléments générés par jour, répartis de minuit à la minute indiquée. Le 23/12/2026 s'arrête avant les derniers éléments écrits.</summary>
    private static readonly (DateTime Day, int Count, int Minutes)[] GeneratedDays =
    [
        (new(2026, 12, 23), 66, 420),
        (new(2026, 12, 22), 64, 1440),
        (new(2026, 12, 21), 63, 1440),
        (new(2026, 12, 20), 66, 1440),
        (new(2026, 12, 19), 72, 1440),
        (new(2026, 12, 18), 72, 1440),
        (new(2026, 12, 17), 72, 1440),
    ];

    private static readonly IReadOnlyList<LogItem> Written =
    [
        // 23/12/2026
        Create(125, "ZEPHI", "STEP_1", "2026-12-23 08:32", LogStatus.Success, "1 204 tarifs lus.\nImport en cours."),
        Create(124, "ZEPHI", "START_PROCESS", "2026-12-23 08:30", LogStatus.Success, "IMPORT_TARIFS démarré.\nFichier des fournisseurs trouvé."),
        Create(123, "MOOR", "STEP_2", "2026-12-23 07:25", LogStatus.Success, "Nouvel essai lancé."),
        Create(122, "MOOR", "STEP_1", "2026-12-23 07:16", LogStatus.Success, "Connexion au CRM établie."),
        Create(121, "MOOR", "START_PROCESS", "2026-12-23 07:15", LogStatus.Success, "MERGE_CLIENTS démarré.\nTables temporaires vidées."),

        // 22/12/2026
        Create(120, "FUNJOB", "STOP_PROCESS", "2026-12-22 22:04", LogStatus.Success, "COLLECT_ECRITURES terminé.\n382 écritures collectées."),
        Create(119, "FUNJOB", "IMPORT_FACTURES", "2026-12-22 20:30", LogStatus.Error, "Colonne « Montant » absente.\nAucune facture importée."),
        Create(118, "SENTO", "STOP_PROCESS", "2026-12-22 17:32", LogStatus.Success, "COLLECT_LIVRAISONS terminé.\n96 livraisons collectées."),
        Create(117, "ZEPHI", "STOP_PROCESS", "2026-12-22 15:12", LogStatus.Error, "MERGE_VENTES annulé par un opérateur.\nLes ventes du jour ne sont pas fusionnées."),
        Create(116, "SENTO", "IMPORT_COMMANDES", "2026-12-22 11:45", LogStatus.Success, "57 commandes importées."),
        Create(115, "MOOR", "CHECK_DOUBLONS", "2026-12-22 06:27", LogStatus.Success, "3 doublons signalés."),
        Create(114, "ZEPHI", "STOP_PROCESS", "2026-12-22 01:15", LogStatus.Success, "COLLECT_REFERENTIELS terminé.\n18 tables copiées."),

        // 21/12/2026
        Create(113, "ZEPHI", "START_PROCESS", "2026-12-21 23:01", LogStatus.Success, "MERGE_ENTREPOT démarré.\n12 tables à alimenter."),
        Create(112, "SENTO", "STEP_3", "2026-12-21 18:36", LogStatus.Warning, "2 archives verrouillées.\nElles seront collectées à la prochaine exécution."),
        Create(111, "FUNJOB", "IMPORT_TAUX_CHANGE", "2026-12-21 16:10", LogStatus.Success, "31 taux importés."),
        Create(110, "SENTO", "STEP_2", "2026-12-21 13:25", null, "Aucun statut transmis par le composant."),
        Create(109, "FUNJOB", "STOP_PROCESS", "2026-12-21 10:06", LogStatus.Success, "MERGE_COMMISSIONS terminé.\nCommissions fusionnées pour 24 commerciaux."),
        Create(108, "MOOR", "CHECK_CATALOGUE", "2026-12-21 08:08", LogStatus.Success, "415 articles vérifiés."),
        Create(107, "FUNJOB", "IMPORT_POINTAGES", "2026-12-21 05:31", null, "Aucun statut transmis par le composant."),
        Create(106, "ZEPHI", "STOP_PROCESS", "2026-12-21 04:00", LogStatus.Success, "COLLECT_STATISTIQUES terminé.\n6 bases analysées."),

        // 20/12/2026
        Create(105, "FUNJOB", "STEP_1", "2026-12-20 21:02", LogStatus.Success, "Éléments variables collectés."),
        Create(104, "SENTO", "STEP_2", "2026-12-20 18:26", LogStatus.Success, "1 980 commandes fusionnées."),
        Create(103, "SENTO", "IMPORT_RETOURS", "2026-12-20 12:40", LogStatus.Success, "14 retours importés."),
        Create(102, "MOOR", "CHECK_ADRESSES", "2026-12-20 09:35", LogStatus.Success, "Toutes les adresses sont valides."),
        Create(101, "ZEPHI", "STOP_PROCESS", "2026-12-20 03:00", LogStatus.Success, "COLLECT_JOURNAUX terminé."),
    ];

    // Déclarée après les champs qu'elle utilise : ils sont initialisés dans l'ordre du fichier.
    public static readonly IReadOnlyList<LogItem> All = [.. Written, .. Generate()];

    private static IEnumerable<LogItem> Generate()
    {
        var code = Written.Max(log => log.CodeExecution);
        foreach (var (day, count, minutes) in GeneratedDays)
        {
            for (var index = 0; index < count; index++)
            {
                code++;
                var subject = Subjects[code % Subjects.Length];
                var name = subject.ToUpperInvariant();
                var quantity = 10 + code * 37 % 900;
                var (component, comment) = (code % 5) switch
                {
                    0 => ("START_PROCESS", $"COLLECT_{name} démarré."),
                    1 => ($"STEP_{1 + code % 3}", $"{quantity} {subject} à traiter."),
                    2 => ($"IMPORT_{name}", $"Import des {subject} terminé.\nLignes importées : {quantity}."),
                    3 => ($"CHECK_{name}", $"Contrôle des {subject} terminé.\nLignes vérifiées : {quantity}."),
                    _ => ("STOP_PROCESS", $"COLLECT_{name} terminé.\nLignes collectées : {quantity}."),
                };

                LogStatus? status = LogStatus.Success;
                if (code % 24 == 0)
                {
                    status = LogStatus.Warning;
                    comment = $"{comment}\nTraitement plus long que prévu.";
                }
                else if (code % 24 == 12)
                {
                    status = null;
                    comment = "Aucun statut transmis par le composant.";
                }

                yield return new LogItem
                {
                    CodeExecution = code,
                    NomApplication = Applications[code * 7 / 5 % Applications.Length],
                    NomComposant = component,
                    DateTraitement = day.AddMinutes(minutes * index / count + code % 5),
                    Statut = status,
                    Commentaire = comment,
                };
            }
        }
    }

    private static LogItem Create(int code, string application, string component, string date, LogStatus? status, string comment) => new()
    {
        CodeExecution = code,
        NomApplication = application,
        NomComposant = component,
        DateTraitement = DateTime.ParseExact(date, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        Statut = status,
        Commentaire = comment,
    };
}
