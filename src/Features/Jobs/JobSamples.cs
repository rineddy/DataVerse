using System.Globalization;

namespace DataVerse.Features.Jobs;

/// <summary>Jeu de données fictif décrit dans SPEC.md : 25 jobs sur 4 jours.</summary>
internal static class JobSamples
{
    public static readonly IReadOnlyList<JobItem> All =
    [
        // 23/12/2026 : 2 exécutés et 3 planifiés
        Executed(1, "Mise à jour des tarifs", "Applique les nouveaux tarifs des fournisseurs.", JobStatus.Running, "2026-12-23 08:30", "00:02:10", "2026-12-24 08:30"),
        Executed(2, "Synchronisation des clients", "Reprend les clients modifiés dans le CRM.", JobStatus.Retry, "2026-12-23 07:15", "00:10:10", "2026-12-24 07:15"),
        Planned(3, "Calcul des stocks", "Recalcule le stock disponible de chaque entrepôt.", "2026-12-23 19:00"),
        Planned(4, "Envoi des relances", "Prépare les relances des factures échues.", "2026-12-23 20:00"),
        Planned(5, "Rapport hebdomadaire", null, "2026-12-23 21:30"),

        // 22/12/2026
        Executed(6, "Export comptable", "Exporte les écritures du jour vers la comptabilité.", JobStatus.Success, "2026-12-22 22:00", "00:04:27", "2026-12-29 22:00"),
        Executed(7, "Import des factures", "Importe les factures reçues des fournisseurs.", JobStatus.Error, "2026-12-22 20:30", "00:00:35", "2026-12-29 20:30"),
        Executed(8, "Suivi des livraisons", "Met à jour l'état des livraisons en cours.", JobStatus.Success, "2026-12-22 17:30", "00:01:48", "2026-12-23 17:30"),
        Executed(9, "Consolidation des ventes", "Regroupe les ventes de tous les magasins.", JobStatus.Canceled, "2026-12-22 14:00", "01:12:05", "2026-12-29 14:00"),
        Executed(10, "Import des commandes", "Importe les commandes du jour.", JobStatus.Success, "2026-12-22 11:45", "00:00:12", "2026-12-23 11:45"),
        Executed(11, "Contrôle des doublons", "Recherche les fiches clients en double.", JobStatus.Success, "2026-12-22 06:20", "00:07:00", "2026-12-29 06:20"),
        Executed(12, "Sauvegarde des référentiels", "Copie les tables de référence.", JobStatus.Success, "2026-12-22 01:00", "00:15:32", "2026-12-23 01:00"),

        // 21/12/2026
        Executed(13, "Chargement de l'entrepôt", "Alimente les tables du décisionnel.", JobStatus.Success, "2026-12-21 23:00", "04:03:20", "2026-12-28 23:00"),
        Executed(14, "Purge des archives", "Supprime les archives de plus de cinq ans.", JobStatus.Success, "2026-12-21 18:35", "00:22:41", "2026-12-28 18:35"),
        Executed(15, "Import des taux de change", "Récupère les taux de change du jour.", JobStatus.Success, "2026-12-21 16:10", "00:00:05", "2026-12-28 16:10"),
        Executed(16, "Export des étiquettes", "Prépare les étiquettes d'expédition.", JobStatus.Success, "2026-12-21 13:25", "00:00:48", "2026-12-28 13:25"),
        Executed(17, "Calcul des commissions", "Calcule les commissions des commerciaux.", JobStatus.Success, "2026-12-21 10:00", "00:06:15", "2026-12-28 10:00"),
        Executed(18, "Mise à jour du catalogue", "Publie les nouveaux articles du catalogue.", JobStatus.Success, "2026-12-21 08:05", "00:03:39", "2026-12-28 08:05"),
        Executed(19, "Import des pointages", "Importe les pointages du personnel.", JobStatus.Success, "2026-12-21 05:30", "00:01:02", "2026-12-28 05:30"),
        Executed(20, "Réindexation des bases", "Reconstruit les index les plus fragmentés.", JobStatus.Success, "2026-12-21 02:00", "02:00:00", null),

        // 20/12/2026
        Executed(21, "Export des salaires", "Transmet les éléments variables de paie.", JobStatus.Success, "2026-12-20 21:00", "00:02:54", "2026-12-27 21:00"),
        Executed(22, "Archivage des commandes", "Archive les commandes soldées.", JobStatus.Success, "2026-12-20 18:15", "00:11:27", "2026-12-27 18:15"),
        Executed(23, "Import des retours", "Importe les retours des magasins.", JobStatus.Success, "2026-12-20 12:40", "00:00:27", "2026-12-27 12:40"),
        Executed(24, "Vérification des adresses", null, JobStatus.Success, "2026-12-20 09:30", "00:05:18", null, isEnabled: false),
        Executed(25, "Nettoyage des journaux", "Vide les journaux techniques anciens.", JobStatus.Success, "2026-12-20 03:00", "00:00:59", "2026-12-27 03:00"),
    ];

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
