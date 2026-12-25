using System.Globalization;

namespace DataVerse.Features.Logs;

/// <summary>Jeu de données fictif décrit dans SPEC.md : 25 logs sur 4 jours.</summary>
internal static class LogSamples
{
    public static readonly IReadOnlyList<LogItem> All =
    [
        // 23/12/2026
        Create(125, "Achats", "MiseAJourTarifs.dtsx", "2026-12-23 08:32", LogStatus.Success, "1 204 tarifs lus.\nMise à jour en cours."),
        Create(124, "Achats", "LectureTarifs.dtsx", "2026-12-23 08:30", LogStatus.Success, "Fichier des fournisseurs trouvé."),
        Create(123, "Clients", "SynchroClients.dtsx", "2026-12-23 07:25", LogStatus.Success, "Nouvel essai lancé."),
        Create(122, "Clients", "ConnexionCrm.dtsx", "2026-12-23 07:16", LogStatus.Success, "Connexion au CRM établie."),
        Create(121, "Clients", "PreparationClients.dtsx", "2026-12-23 07:15", LogStatus.Success, "Tables temporaires vidées."),

        // 22/12/2026
        Create(120, "Finance", "ExportComptable.dtsx", "2026-12-22 22:04", LogStatus.Success, "382 écritures exportées."),
        Create(119, "Finance", "ImportFactures.dtsx", "2026-12-22 20:30", LogStatus.Error, "Colonne « Montant » absente.\nAucune facture importée."),
        Create(118, "Logistique", "SuiviLivraisons.dtsx", "2026-12-22 17:32", LogStatus.Success, "96 livraisons mises à jour."),
        Create(117, "Ventes", "ConsolidationVentes.dtsx", "2026-12-22 15:12", LogStatus.Error, "Exécution annulée par un opérateur.\nLes ventes du jour ne sont pas consolidées."),
        Create(116, "Commandes", "ImportCommandes.dtsx", "2026-12-22 11:45", LogStatus.Success, "57 commandes importées."),
        Create(115, "Clients", "ControleDoublons.dtsx", "2026-12-22 06:27", LogStatus.Success, "3 doublons signalés."),
        Create(114, "Exploitation", "SauvegardeReferentiels.dtsx", "2026-12-22 01:15", LogStatus.Success, "18 tables copiées."),

        // 21/12/2026
        Create(113, "Décisionnel", "ChargementEntrepot.dtsx", "2026-12-21 23:01", LogStatus.Success, "Chargement démarré.\n12 tables à alimenter."),
        Create(112, "Exploitation", "PurgeArchives.dtsx", "2026-12-21 18:36", LogStatus.Warning, "2 archives verrouillées.\nElles seront supprimées à la prochaine exécution."),
        Create(111, "Finance", "ImportTauxChange.dtsx", "2026-12-21 16:10", LogStatus.Success, "31 taux importés."),
        Create(110, "Logistique", "ExportEtiquettes.dtsx", "2026-12-21 13:25", null, "Aucun statut transmis par le composant."),
        Create(109, "Ventes", "CalculCommissions.dtsx", "2026-12-21 10:06", LogStatus.Success, "Commissions calculées pour 24 commerciaux."),
        Create(108, "Achats", "MiseAJourCatalogue.dtsx", "2026-12-21 08:08", LogStatus.Success, "415 articles publiés."),
        Create(107, "Personnel", "ImportPointages.dtsx", "2026-12-21 05:31", null, "Aucun statut transmis par le composant."),
        Create(106, "Exploitation", "ReindexationBases.dtsx", "2026-12-21 04:00", LogStatus.Success, "Index reconstruits sur 6 bases."),

        // 20/12/2026
        Create(105, "Personnel", "ExportSalaires.dtsx", "2026-12-20 21:02", LogStatus.Success, "Éléments variables transmis."),
        Create(104, "Commandes", "ArchivageCommandes.dtsx", "2026-12-20 18:26", LogStatus.Success, "1 980 commandes archivées."),
        Create(103, "Logistique", "ImportRetours.dtsx", "2026-12-20 12:40", LogStatus.Success, "14 retours importés."),
        Create(102, "Clients", "VerificationAdresses.dtsx", "2026-12-20 09:35", LogStatus.Success, "Toutes les adresses sont valides."),
        Create(101, "Exploitation", "NettoyageJournaux.dtsx", "2026-12-20 03:00", LogStatus.Success, "Journaux de novembre supprimés."),
    ];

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
