# DataVerse

Ce document est la **spécification** de l'application : il décrit ce qu'elle doit faire. Les choix techniques et les règles de code sont dans `AGENTS.md`.

Les éléments marqués *(provisoire)* sont des hypothèses à confirmer.

## Objectif

Consulter les jobs SQL Server Agent, qui lancent des packages SSIS, et leurs logs depuis un navigateur, sur le réseau interne de l'entreprise *(provisoire)*.

## Exigences générales

- L'application est livrée en **un seul exe** pour Windows 64 bits, sans rien d'autre à installer.
- L'exe a la même icône que l'onglet du navigateur, décrite dans « Titre des pages ».
- Un double-clic démarre le serveur dans une console et ouvre la page dans le navigateur, sauf si un onglet est déjà ouvert sur ce PC : il se reconnecte alors tout seul.
- Elle tourne sur un seul PC ; les collègues y accèdent par le réseau avec leur navigateur.
- L'interface est en français.

## Interface

La page est découpée en 3 colonnes, ou 2 sans sélection :

| Colonne | Contenu |
|---|---|
| SideBar | Navigation vers les vues Jobs SSIS et Logs applicatifs ; chaque lien est précédé de son icône, la vue active est mise en évidence |
| MainPanel | La liste de la vue choisie |
| DetailPanel | Le détail de l'élément sélectionné. Il n'est affiché que si une ligne est sélectionnée ; sinon, le MainPanel prend sa place |

- L'application s'ouvre sur la vue Jobs SSIS.
- Un clic n'importe où sur une ligne affiche son détail.
- Quand une ligne est sélectionnée, les touches Haut et Bas sélectionnent la ligne précédente ou suivante, d'une section à l'autre, et affichent son détail. La liste défile si besoin pour montrer la ligne. En haut et en bas de la liste, la sélection ne bouge plus. Le bouton Précédent du navigateur ne repasse pas par les lignes parcourues ainsi. Après un clic dans le détail, il faut cliquer sur une ligne pour reprendre la navigation.
- Chaque vue et chaque élément ont leur propre adresse (`/jobs`, `/jobs/<Id>`, `/logs/<Code>`), que l'on peut partager. Le bouton Précédent du navigateur fonctionne.
- Dans une liste, seul le contenu du tableau défile : le titre reste visible. Le défilement s'arrête au début d'une ligne.
- La date de section reste visible en haut du tableau tant qu'une ligne de ce jour est affichée.
- En fin de défilement, la dernière section est entière, avec sa date en haut du tableau. Le vide en dessous vaut la hauteur de la zone moins celle de la section : il n'y en a pas si la section est plus haute que la zone.

### Quand la page change de taille

| Taille | Conditions | Modifications |
|---|---|---|
| **Taille-L** | largeur ≥ 1400 px | **DetailPanel :** il fait 450 px de large. |
| **Taille-M** | largeur < 1400 px | **SideBar :** elle passe au-dessus des deux autres colonnes, sur toute la largeur. Elle tient sur une seule ligne compacte, avec le nom de l'application puis les liens. Si la largeur ne suffit pas, cette ligne défile horizontalement. |
| | | **Colonne Planifié :** dans la liste des jobs, elle passe en dessous du nom. |
| | | **Colonne Durée :** dans la liste des jobs, elle passe en dessous de Exécuté le, alignée à droite comme l'heure. |
| | | **Colonne Application :** dans la liste des logs, elle passe en dessous de la date, alignée à droite comme l'heure. |
| | | **Colonne Commentaire :** dans la liste des logs, elle passe en dessous du composant, alignée sur son nom, et s'étend jusqu'au bord droit. |
| **Taille-S** | largeur < 1100 px | **Colonnes :** elles s'empilent sur toute la largeur, dans l'ordre SideBar, MainPanel, DetailPanel. |
| | | **Détail ouvert :** le DetailPanel reste sous la liste. Il occupe au plus la moitié de la hauteur de la page, et défile si son contenu est plus haut. |
| | | **Colonnes du détail :** le détail est réparti en 2 colonnes de même largeur, séparées par un trait vertical. Description (Détail du Job) ou Commentaire (Détail du Log) passe dans la colonne de droite, sans la barre horizontale qui précède. Le titre reste au-dessus et Fermer en dessous. |
| | | **Sans sélection :** la liste occupe toute la hauteur sous la SideBar. |
| | | **Séparations :** les traits entre les colonnes deviennent horizontaux. |

Les modifications se cumulent : la Taille-S reprend celles de la Taille-M.

## Écrans

| Écran | Adresse | Colonne |
|---|---|---|
| Jobs SSIS (accueil) | `/jobs` | MainPanel |
| Détail du Job | `/jobs/<Id>` | DetailPanel, à côté de la liste |
| Logs applicatifs | `/logs` | MainPanel |
| Détail du Log | `/logs/<Code>` | DetailPanel, à côté de la liste |

### Titre des pages

Le titre affiché dans l'onglet du navigateur suit le format `<Vue> - DataVerse`.

| Page | Adresse | Titre |
|---|---|---|
| Jobs SSIS | `/jobs`, `/jobs/<Id>` | `Jobs SSIS - DataVerse` |
| Logs applicatifs | `/logs`, `/logs/<Code>` | `Logs applicatifs - DataVerse` |
| Adresse inconnue | toutes les autres | `Page introuvable - DataVerse` |

Le titre reste celui de la vue quand un détail est ouvert.

Il est précédé d'une icône SVG, la même sur toutes les pages : une base de données en blanc `Text`, sur un carré arrondi bleu `Action`.

### Jobs SSIS

- **Titre :** « Jobs SSIS », précédé de l'icône `Jobs`, dans la couleur et à la taille du titre.
- **Synchro :** un bouton bleu, à gauche des critères de filtrage. Les deux sont dans 2 colonnes séparées par une barre verticale sur toute la hauteur : si les critères occupent plusieurs lignes, ils restent dans leur colonne. Il relit les jobs, avec l'affichage du chargement (voir « Cas à prévoir »). La liste reste affichée et utilisable pendant la lecture, puis se met à jour sur place. Les critères, le job sélectionné et la position de défilement sont conservés. Le bouton est désactivé pendant un chargement.
  - **Texte :** l'heure de la dernière synchro, l'icône `Sync`, puis « Synchro » : `14:32 ⟳ Synchro`.
  - **Heure :** au format `TimeOnly`, celle de la dernière synchro des jobs affichés, même faite par quelqu'un d'autre (voir « Cache »). Avant la première : `-`. Pendant une nouvelle lecture, l'heure précédente reste affichée. La date complète apparaît au survol.
- **Critères de filtrage :** sous le titre, sur une ou plusieurs lignes selon la place. Un job est affiché s'il respecte tous les critères ; un critère vide ne filtre rien.
  - **Nom :** le nom contient le texte saisi dans le champ « Nom du job », sans tenir compte des majuscules ni des accents. La liste se met à jour pendant la saisie.
  - **Statut :** un bouton par statut, plus un pour « Sans statut », avec la même icône ou le même tiret que dans la liste et le libellé au survol. `Spinner` n'y tourne pas. Un clic, Entrée ou Espace active ou désactive le bouton. Plusieurs choix possibles : le job a l'un des statuts choisis.
  - **Période d'exécution :** un bouton ouvre un calendrier pour choisir le premier et le dernier jour, compris, sur Exécuté le. Les jobs non exécutés sont alors masqués. Voir « Calendrier de la période ».
  - **Adresse :** les critères y sont écrits (`/jobs?name=import&status=error&status=canceled&from=2026-12-21&to=2026-12-22`, et `status=none` sans statut). Ils restent quand on ouvre, change ou ferme un détail. Une valeur incorrecte est ignorée. Le lien Jobs SSIS de la SideBar les efface. Le bouton Précédent ne repasse pas par chaque changement de critère.
  - **Aucun résultat :** « Aucun job ne correspond aux critères. »
  - **Job sélectionné masqué par un critère :** son détail reste ouvert.
- **Colonnes** *(provisoire)* : Exécuté le, Durée, Nom, Planifié. Le tableau n'a pas de ligne d'en-tête.
- **Sections :** les jobs d'un même jour sont précédés d'une ligne avec la date d'exécution, au format `DayOnly`. Les jobs sans date sont sous « Non exécutés », à la fin.
- **Exécuté le :** au format `TimeOnly`, dans la même colonne que la date de section. Les deux sont alignées à droite, et la colonne a la largeur de son contenu. La date complète est dans le Détail du Job.
- **Durée :** au format `Humanized`, précédée de l'icône `Chrono` et alignée à gauche, dans une colonne à la largeur de son contenu. En Taille-M et en Taille-S, elle passe en dessous de Exécuté le. Sans durée : la cellule est vide.
- **Nom :** dans une colonne à la largeur de son contenu, sans retour à la ligne. Planifié occupe le reste, ou passe en dessous du nom en Taille-M et en Taille-S.
- **Planifié :** au format `Date`, précédé de l'icône `Calendar`. Si la place manque, la date est tronquée et se termine par « … ». Sans date : `-`, sans icône.
- **Statut :** pas de colonne. Son icône, dans sa couleur, précède le nom. Le libellé apparaît au survol de l'icône. Non renseigné : pas d'icône, mais un tiret `-` en texte simple à sa place, sans libellé, ni infobulle, ni couleur, centré sur la largeur d'une icône pour que les noms restent alignés.
- **Clic sur une ligne :** ouvre le Détail du Job.
- **Sans sélection :** le DetailPanel n'est pas affiché.

```text
┌────────────────────┬────────────────────────────────────────────────────────┐
│ DataVerse          │ Jobs SSIS                                              │
│                    │ [14:32 ⟳ Synchro] │ [Nom du job] [◌][✓][✗][◌][□][-]    │
│                    │                   │ [Période d'exécution]              │
│ [Jobs SSIS]        │   2026-12-23                                           │
│  Logs applicatifs  │        08:30  2min 10s  ◌ IMPORT_TARIFS          12-24 │
│                    │   2026-12-22                                           │
│                    │        22:00  4min 27s  ✓ COLLECT_ECRITURES      12-29 │
│                    │        20:30  35s       ✗ IMPORT_FACTURES        12-29 │
│                    │ Non exécutés                                           │
│                    │            -            - MERGE_STOCKS           12-23 │
└────────────────────┴────────────────────────────────────────────────────────┘
```

#### Calendrier de la période

Il est identique dans les filtres des jobs et des logs, sauf le libellé sans période : « Période d'exécution » ou « Période du log ».

- **Bouton :** l'icône `Calendar`, puis la période au format `Period`, ou le libellé sans période. Avec une seule date : « Depuis le 2026-12-21 » ou « Jusqu'au 2026-12-22 ».
- **Ouverture :** sous le bouton, par-dessus la page, sur le mois du premier jour de la période, ou à défaut du dernier. Sans période : le mois en cours.
- **Contenu :** un seul mois, semaines du lundi au dimanche, avec `‹` et `›` pour changer de mois. Le jour actuel est encadré.
- **Choix :** le premier clic choisit le premier jour, et la liste montre aussitôt les éléments depuis ce jour. Le second clic choisit le dernier jour et ferme le calendrier. Si le second jour est avant le premier, ils sont échangés ; deux clics sur le même jour ne gardent que lui. Quand la période est complète, un nouveau clic en commence une autre.
- **Raccourcis :** « Aujourd'hui », « 7 derniers jours » (aujourd'hui compris), « Ce mois-ci » (du 1er à aujourd'hui) et « Effacer ». Chacun s'applique et ferme le calendrier.
- **Clavier :** les flèches passent d'un jour ou d'une semaine à l'autre, y compris d'un mois à l'autre. Entrée ou Espace choisit le jour.
- **Fermeture :** Échap ou un clic à côté ferme le calendrier et garde les choix déjà faits.

```text
[ 2026-12-21 – 2026-12-22    ]
┌────────────────────────────┐
│ ‹      décembre 2026     › │
│  L   M   M   J   V   S   D │
│      1   2   3   4   5   6 │
│  7   8   9  10  11  12  13 │
│ 14  15  16  17  18  19  20 │
│[21][22] 23  24  25  26  27 │
│ 28  29  30  31             │
│                            │
│ Aujourd'hui  7 derniers j. │
│ Ce mois-ci   Effacer       │
└────────────────────────────┘
```

### Détail du Job

- **Titre :** « Détail du Job », identique pour tous les jobs.
- **Champs, dans l'ordre :** Id, Nom, Actif, Exécuté le, Durée, Statut, Planifié, puis Description avec la valeur sous le libellé.
- **Icônes :** à gauche du libellé, dans sa couleur, `Jobs` pour Nom, `Bulb` pour Actif, `CalendarCheck` pour Exécuté le, `Chrono` pour Durée, `Flag` pour Statut et `Calendar` pour Planifié ; elles restent affichées si la valeur est absente (`-`). Id n'a pas d'icône : son libellé est décalé pour rester aligné avec les autres. L'icône du statut, dans la couleur du statut, reste devant sa valeur ; sans statut : `-`, sans icône.
- **Séparations :** une barre horizontale avant Nom, avant Exécuté le, avant Planifié et avant Description.
- La ligne du job reste mise en évidence dans la liste.
- **Job inexistant :** « Ce job n'existe pas. »

```text
┌────────────────────────────────────────────────┐
│ Détail du Job                                  │
│                                                │
│ Id            5f0c1a52-0000-4000-8000-…        │
│ ────────────────────────────────────────────── │
│ Nom           IMPORT_COMMANDES                 │
│ Actif         Oui                              │
│ ────────────────────────────────────────────── │
│ Exécuté le    2026-12-23 01:00                 │
│ Durée         00:00:12                         │
│ Statut        ✗ Erreur                         │
│ ────────────────────────────────────────────── │
│ Planifié      2026-12-24 01:00                 │
│ ────────────────────────────────────────────── │
│ Description                                    │
│ Importe les commandes du jour.                 │
│                                                │
│ Fermer                                         │
└────────────────────────────────────────────────┘
```

### Logs applicatifs

- **Titre :** « Logs applicatifs », précédé de l'icône `Logs`, dans la couleur et à la taille du titre.
- **Synchro :** le même bouton que dans Jobs SSIS, à la même place et avec les mêmes règles. Il relit les logs ; son heure est celle de la dernière synchro des logs affichés.
- **Critères de filtrage :** sous le titre, sur une ou plusieurs lignes selon la place. Un log est affiché s'il respecte tous les critères ; un critère vide ne filtre rien.
  - **App ou Composant ou Commentaire :** le texte saisi est découpé en mots, séparés par des espaces. Chaque mot doit être contenu dans l'application, le composant ou le commentaire ; tous doivent être trouvés, dans n'importe quel ordre et pas forcément dans le même champ. Par exemple, « zephi stop » trouve les logs `STOP_PROCESS` de `ZEPHI`. Les majuscules et les accents sont ignorés. La liste se met à jour pendant la saisie.
  - **Statut :** un bouton par statut, plus un pour « Sans statut », avec les mêmes règles que dans le filtre des jobs.
  - **Période du log :** un bouton ouvre un calendrier pour choisir le premier et le dernier jour, compris, sur Date. Voir « Calendrier de la période ».
  - **Adresse :** les critères y sont écrits (`/logs?text=funjob%20montant&status=error&status=warning&from=2026-12-21&to=2026-12-22`, et `status=none` sans statut), avec les mêmes règles que pour les jobs. Le lien Logs applicatifs de la SideBar les efface.
  - **Aucun résultat :** « Aucun log ne correspond aux critères. »
  - **Log sélectionné masqué par un critère :** son détail reste ouvert.
- **Colonnes** *(provisoire)* : Date, Application, Composant, Commentaire. Le tableau n'a pas de ligne d'en-tête.
- **Sections :** les logs d'un même jour sont précédés d'une ligne avec la date, au format `DayOnly`.
- **Date :** au format `TimeOnly`, dans la même colonne que la date de section. Les deux sont alignées à droite, et la colonne a la largeur de son contenu. La date complète est dans le Détail du Log.
- **Application :** à droite de la date, précédée de l'icône `Computer` et alignée à gauche, dans une colonne à la largeur de son contenu, sans retour à la ligne. En Taille-M et en Taille-S, elle passe en dessous de la date.
- **Composant :** dans une colonne à la largeur de son contenu, sans retour à la ligne.
- **Commentaire :** dans la couleur `MutedText`. Il occupe toute la place restante, sur une seule ligne, ou passe en dessous du composant en Taille-M et en Taille-S. S'il est trop long, il est tronqué et se termine par « … » ; il est entier dans le Détail du Log.
- **Statut :** pas de colonne. Son icône, dans sa couleur, précède le nom du composant. Le libellé apparaît au survol de l'icône. Non renseigné : pas d'icône, mais un tiret `-` en texte simple à sa place, sans libellé, ni infobulle, ni couleur, centré sur la largeur d'une icône pour que les composants restent alignés.
- **Clic sur une ligne :** ouvre le Détail du Log.
- **Sans sélection :** le DetailPanel n'est pas affiché.

```text
┌────────────────────┬────────────────────────────────────────────────────────┐
│ DataVerse          │ Logs applicatifs                                       │
│                    │ [14:32 ⟳ Synchro] │ [App ou Composant ou Commentaire]  │
│                    │                   │ [✓][▲][✗][-] [Période du log]      │
│  Jobs SSIS         │   2026-12-22                                           │
│ [Logs applicatifs] │        20:30  FUNJOB  ✗ IMPORT_FACTURES  Colonne « Mo… │
│                    │        17:32  SENTO   ✓ STOP_PROCESS     COLLECT_LIVR… │
│                    │   2026-12-21                                           │
│                    │        18:36  SENTO   ▲ STEP_3           2 archives v… │
└────────────────────┴────────────────────────────────────────────────────────┘
```

### Détail du Log

- **Titre :** « Détail du Log », identique pour tous les logs.
- **Champs, dans l'ordre :** Code, Application, Composant, Date, Statut, puis Commentaire avec la valeur sous le libellé.
- **Icônes :** à gauche du libellé, dans sa couleur, `Computer` pour Application, `Logs` pour Composant, `Calendar` pour Date et `Flag` pour Statut. Code n'a pas d'icône : son libellé est décalé pour rester aligné avec les autres. L'icône du statut, dans la couleur du statut, reste devant sa valeur ; sans statut : `-`, sans icône.
- **Séparations :** une barre horizontale avant Application, avant Date et avant Commentaire.
- Le commentaire est affiché en entier, avec ses retours à la ligne.
- La ligne du log reste mise en évidence dans la liste.
- **Log inexistant :** « Cette entrée n'existe pas. »

```text
┌────────────────────────────────────────────────┐
│ Détail du Log                                  │
│                                                │
│ Code          102                              │
│ ────────────────────────────────────────────── │
│ Application   SENTO                            │
│ Composant     IMPORT_COMMANDES                 │
│ ────────────────────────────────────────────── │
│ Date          2026-12-23 01:00                 │
│ Statut        ✗ Erreur                         │
│ ────────────────────────────────────────────── │
│ Commentaire                                    │
│ Colonne « Montant » absente.                   │
│ Aucune commande importée.                      │
│                                                │
│ Fermer                                         │
└────────────────────────────────────────────────┘
```

### Règles communes

- **Dates :** voir « Formatage des dates ». La maquette de la liste des jobs abrège Planifié.
- **Icônes :** les maquettes les remplacent par des caractères (`✓`, `✗`, `▲`, `□`, `-`, `◌` pour le spinner et `⟳` pour `Sync`), et n'affichent ni `Chrono`, ni `Calendar`, ni `Computer`, ni celles de la SideBar et des libellés du détail.
- **Champ absent :** affiché `-`, en texte simple, centré sur la largeur d'une icône (16 px), sauf la Durée dans la liste des jobs, laissée vide.
- **Fermer :** ferme le détail et revient à la liste, sans sélection : le DetailPanel disparaît. Les critères de filtrage restent.

### Cas à prévoir

| Cas | Affichage |
|---|---|
| Liste vide | « Aucun job. » ou « Aucun log. » dans le MainPanel, quand la source ne contient rien |
| Chargement | Une barre de progression, seule et sans texte, dans une bulle ancrée sous le bouton Synchro comme une infobulle : alignée sur son bord gauche et de la même largeur. Elle est par-dessus la page et ne déplace pas la liste. Elle apparaît avec `ShowBar` et disparaît avec `HideBar` (voir « Animations ») |
| SQL Server inaccessible *(provisoire)* | Message d'erreur et bouton « Réessayer » dans le MainPanel |

La barre de progression n'indique pas de pourcentage, car la durée de la lecture n'est pas connue : un segment la parcourt avec `Progress` (voir « Animations »).

- **Première lecture**, quand il n'y a encore rien à afficher : la zone de la liste est vide. Le titre et le filtre de la vue sont affichés, mais le filtre est désactivé. Si l'adresse désigne un élément, le DetailPanel est affiché mais reste vide jusqu'à la fin du chargement.
- **Synchro suivante :** la liste, le filtre et le détail restent affichés et utilisables ; seul le bouton Synchro est désactivé.

## Présentation

### Palette de couleurs

L'application a un seul thème, sombre, quel que soit celui du navigateur. Codes *(provisoire)*.

| Rôle | Nom | Code | Usages |
|---|---|---|---|
| **Traits** | `Border` | `#3a3d42` | Séparation des colonnes et des lignes de tableau, barres des détails, bordure des champs, des boutons et du calendrier du filtre, barre qui suit le bouton Synchro, fond de la barre de progression |
| | `Focus` | `#8ab8ff` | Contour de la ligne sélectionnée au clavier, du champ, du bouton ou du jour actif du filtre |
| **Fonds** | `Background` | `#121212` | MainPanel et DetailPanel |
| | `Surface` | `#1b1d20` | SideBar, ligne de tableau survolée, fond des champs, du bouton de période et du calendrier du filtre, bulle de la barre de progression |
| | `Hover` | `#3a3d42` | Lien de la SideBar survolé, bouton ou jour du filtre survolé |
| | `Action` | `#1f5fbf` | Bouton Synchro, fond de l'icône de l'onglet |
| | `ActionHover` | `#2a6fd6` | Bouton Synchro survolé |
| | `Selected` | `#22344d` | Vue active dans la SideBar, ligne sélectionnée, bouton de statut et jours choisis dans le filtre |
| **Textes** | `Text` | `#ffffff` | Titres et contenu, texte saisi et libellés du filtre |
| | `MutedText` | `#a0a6b0` | Libellés du détail, commentaire dans la liste des logs, icônes `Chrono` et `Calendar`, icône `Computer` dans la liste des logs, icônes à gauche des libellés du détail, textes « Nom du job », « App ou Composant ou Commentaire », « Période d'exécution » et « Période du log » des filtres vides, jours de la semaine et bordure du jour actuel dans le calendrier |
| | `Accent` | `#8ab8ff` | Liens, vue active dans la SideBar, bordure d'un bouton de statut choisi, du premier et du dernier jour de la période dans le filtre, segment de la barre de progression |
| **Statuts** | `Running` | `#8ab8ff` | En cours |
| | `Success` | `#6fd397` | Succès |
| | `Warning` | `#f0b557` | Alerte, Nouvel essai, Annulé |
| | `Error` | `#ff9a9a` | Erreur |
| **Icônes** | *(couleur du statut)* | - | Icônes SVG des statuts : même couleur que le libellé |

### Icônes SVG

Le tracé fait foi : il suffit, avec les règles ci-dessous, pour redessiner chaque icône à l'identique. Les dessins ne sont qu'un aperçu de l'axe des traits.

- **Grille :** 16 × 16 (`viewBox="0 0 16 16"`), origine en haut à gauche, affichée en 16 px, ou à la taille du texte dans un titre.
- **Trait :** épaisseur 2, bouts et angles arrondis, sans remplissage.
- **Couleur :** celle du texte ou du statut (`currentColor`).
- **Animation :** seule `Spinner` est animée, avec `Spin` (voir « Animations »).

| Nom | Forme | Tracé | Usages |
|---|---|---|---|
| `Success` | coche | `M3 8 L6 11 L13 4` | Statut Succès |
| `Error` | croix | `M4 4 L12 12 M12 4 L4 12` | Statut Erreur |
| `Warning` | triangle | `M8 3 L14 13 L2 13 Z` | Statut Alerte |
| `Canceled` | carré | `M4 4 L12 4 L12 12 L4 12 Z` | Statut Annulé |
| `Spinner` | trois quarts de cercle, animé | `M8 3 A5 5 0 1 1 3 8` | Statuts En cours et Nouvel essai |
| `Chrono` | chronomètre | `M6 1 L10 1 M8 4 A5 5 0 1 1 8 14 A5 5 0 1 1 8 4 M8 9 L10 7` | Durée dans la liste des jobs et le Détail du Job |
| `Calendar` | calendrier | `M3 4 L13 4 L13 14 L3 14 Z M3 8 L13 8 M6 2 L6 4 M10 2 L10 4` | Planifié dans la liste des jobs, Planifié dans le Détail du Job, Date dans le Détail du Log, bouton de période des filtres |
| `CalendarCheck` | calendrier avec une coche | `M3 4 L13 4 L13 14 L3 14 Z M6 2 L6 4 M10 2 L10 4 M6 9 L7 10 L10 7` | Exécuté le dans le Détail du Job |
| `Jobs` | triangle de lecture | `M5 3 L12 8 L5 13 Z` | Jobs SSIS dans la SideBar et titre de la liste des jobs, Nom dans le Détail du Job |
| `Sync` | deux flèches en cercle | `M3 8 A5 5 0 0 1 12 5 M12 2 L12 5 L9 5 M13 8 A5 5 0 0 1 4 11 M4 14 L4 11 L7 11` | Bouton Synchro |
| `Logs` | lignes de texte | `M3 4 L13 4 M3 8 L13 8 M3 12 L9 12` | Logs applicatifs dans la SideBar et titre de la liste des logs, Composant dans le Détail du Log |
| `Flag` | drapeau | `M4 14 L4 2 L13 2 L11 5 L13 8 L4 8` | Statut dans le Détail du Job et le Détail du Log |
| `Bulb` | ampoule | `M6 11 A5 5 0 1 1 10 11 Z M7 14 L9 14` | Actif dans le Détail du Job |
| `Computer` | écran d'ordinateur | `M2 3 L14 3 L14 11 L2 11 Z M8 11 L8 14 M5 14 L11 14` | Application dans la liste des logs et le Détail du Log |

```text
Success            Error              Warning            Canceled

................   ................   ................   ................
................   ................   ................   ................
................   ................   ................   ................
................   ................   ........#.......   ................
.............#..   ....#.......#...   .......#.#......   ....#########...
............#...   .....#.....#....   .......#.#......   ....#.......#...
...........#....   ......#...#.....   ......#...#.....   ....#.......#...
..........#.....   .......#.#......   ......#...#.....   ....#.......#...
...#.....#......   ........#.......   .....#.....#....   ....#.......#...
....#...#.......   .......#.#......   ....#.......#...   ....#.......#...
.....#.#........   ......#...#.....   ....#.......#...   ....#.......#...
......#.........   .....#.....#....   ...#.........#..   ....#.......#...
................   ....#.......#...   ...#.........#..   ....#########...
................   ................   ..#############.   ................
................   ................   ................   ................
................   ................   ................   ................
```

```text
Spinner            Jobs               Logs

................   ................   ................
................   ................   ................
................   ................   ................
........###.....   .....#..........   ................
..........###...   .....###........   ...###########..
............#...   .....#..#.......   ................
............##..   .....#...#......   ................
.............#..   .....#....##....   ................
...#.........#..   .....#......#...   ...###########..
...#.........#..   .....#....##....   ................
...##.......##..   .....#...#......   ................
....#.......#...   .....#..#.......   ................
....###...###...   .....###........   ...#######......
......#####.....   .....#..........   ................
................   ................   ................
................   ................   ................
```

```text
Chrono             Calendar           Sync

................   ................   ................
......#####.....   ................   ................
................   ......#...#.....   ............#...
................   ......#...#.....   ......#####.#...
......#####.....   ...###########..   ....###...###...
....###...###...   ...#.........#..   ....#....####...
....#.......#...   ...#.........#..   ...##...........
...##.....#.##..   ...#.........#..   ...#............
...#.....#...#..   ...###########..   ...#.........#..
...#....#....#..   ...#.........#..   .............#..
...#.........#..   ...#.........#..   ............##..
...##.......##..   ...#.........#..   ....####....#...
....#.......#...   ...#.........#..   ....###...###...
....###...###...   ...#.........#..   ....#.#####.....
......#####.....   ...###########..   ....#...........
................   ................   ................
```

```text
Flag               Bulb               Computer           CalendarCheck

................   ................   ................   ................
................   .......###......   ................   ................
....##########..   .....###.###....   ................   ......#...#.....
....#.......##..   ....##.....##...   ..#############.   ......#...#.....
....#......##...   ...##.......##..   ..#...........#.   ...###########..
....#......#....   ...#.........#..   ..#...........#.   ...#.........#..
....#......##...   ...#.........#..   ..#...........#.   ...#.........#..
....#.......##..   ...#.........#..   ..#...........#.   ...#......#..#..
....##########..   ...#.........#..   ..#...........#.   ...#.....#...#..
....#...........   ...##.......##..   ..#...........#.   ...#..#.#....#..
....#...........   ....##.....##...   ..#...........#.   ...#...#.....#..
....#...........   .....#######....   ..#############.   ...#.........#..
....#...........   ................   ........#.......   ...#.........#..
....#...........   ................   ........#.......   ...#.........#..
....#...........   .......###......   .....#######....   ...###########..
................   ................   ................   ................
```

### Animations

| Nom | Animation | Usages |
|---|---|---|
| `Spin` | Rotation autour du centre de l'icône, dans le sens des aiguilles d'une montre : un tour par seconde, en boucle, à vitesse constante | Icône `Spinner` des statuts En cours et Nouvel essai, dans la liste des jobs et le Détail du Job, mais pas dans le filtre |
| `Progress` | Un segment, large de 30 % de la barre, la parcourt de gauche à droite en 0,5 seconde, en boucle, à vitesse constante | Barre de progression pendant un chargement |
| `ShowBar` | Dès le début de la lecture, la bulle glisse de quelques pixels vers le bas depuis le bouton Synchro en 0,2 seconde, avec un fondu. Courbe `easeOutCubic` : départ rapide, puis ralentissement | Bulle de la barre de progression |
| `HideBar` | Dès la fin de la lecture, la bulle remonte vers le bouton Synchro en 0,2 seconde, avec un fondu. Courbe `easeOutCubic` | Bulle de la barre de progression |
| `ShowDetail` | Le panneau glisse depuis la droite, ou depuis le bas en Taille-S, en 0,2 seconde, avec un fondu. La liste prend sa taille finale dès le début, pour rester fluide et garder la ligne sélectionnée visible. Courbe `easeOutCubic` | DetailPanel, quand une ligne est sélectionnée |
| `HideDetail` | Le panneau repart vers la droite, ou vers le bas en Taille-S, en 0,2 seconde, avec un fondu. Son contenu reste affiché pendant qu'il glisse. La liste reprend sa place à la fin, ou progressivement en Taille-S. Courbe `easeOutCubic` | DetailPanel, quand il n'y a plus de sélection |

Le DetailPanel ne glisse pas quand on passe d'une ligne à l'autre, quand on change de vue, ni quand la page s'ouvre directement sur un détail.

Si les animations réduites sont activées dans le système, `Spin` et `Progress` ralentissent : 2 secondes par tour ou par passage. Avec les quatre autres, la bulle ou le panneau apparaît et disparaît d'un coup, sans glisser.

### Formatage des dates

| Nom | Format | Exemple | Usages |
|---|---|---|---|
| `Date` | `yyyy-MM-dd HH:mm` | `2026-12-30 23:50` | Planifié dans la liste des jobs, Exécuté le et Planifié dans le Détail du Job, Date dans le Détail du Log, survol du bouton Synchro |
| `DayOnly` | `yyyy-MM-dd` | `2026-12-30` | Date de section dans les listes des jobs et des logs |
| `TimeOnly` | `HH:mm` | `23:50` | Exécuté le dans la liste des jobs, Date dans la liste des logs, bouton Synchro |
| `Period` | `yyyy-MM-dd` | `2026-12-30` | Bouton de période des filtres des jobs et des logs |

### Formatage des durées

| Nom | Format | Usages |
|---|---|---|
| `Duration` | `11:00:01` | Durée dans le Détail du Job |
| `Humanized` | `4H 3min` / `10min 10s` / `5s` | Durée dans la liste des jobs |

`Humanized` affiche les deux plus grandes unités, sans celles à zéro : `2H` et non `2H 0min`. Les secondes sont ignorées à partir d'une heure.

### Formatage des textes

| Font | Taille | Usages |
|---|---|---|
| Segoe UI, gras | 24 px | Titre du MainPanel |
| Segoe UI, gras | 18,4 px | Titre du DetailPanel |
| Segoe UI, gras | 16 px | Nom de l'application, date de section |
| Segoe UI, semi-gras | 16 px | Vue active dans la SideBar |
| Segoe UI, normal | 16 px | Contenu des tableaux et du détail, libellés, liens, messages |

## Fonctionnalités

### Consultation et filtrage des jobs

Consultation seule *(provisoire)*.

Écrans : Jobs SSIS et Détail du Job.

### Consultation et filtrage des logs

Consultation seule *(provisoire)*.

Écrans : Logs applicatifs et Détail du Log.

Une entrée est identifiée par son code, unique pour chaque log.

## Données

### Sources

- **Jobs et logs :** lus depuis SQL Server. L'application ne les modifie pas *(provisoire)* et n'en garde une copie qu'en mémoire (voir « Cache »).
- **État de l'application :** enregistré par DataVerse dans `dataverse.db` (SQLite), à côté de l'exe. Par exemple, l'historique des filtres et l'historique des recherches.

### Cache

- **Contenu :** la dernière liste lue des jobs et celle des logs, chacune avec l'heure de sa synchro. Il est en mémoire et commun à tous les utilisateurs.
- **Ouverture d'une vue :** elle affiche aussitôt le cache, sans relire la source. S'il est vide, elle lit la source et le remplit.
- **Synchro :** le bouton relit toujours la source et remplace le cache. Les demandes faites pendant une lecture attendent son résultat, sans en lancer une autre. Si la lecture échoue, le cache précédent est conservé.
- **Autres navigateurs déjà ouverts :** ils gardent leur liste et leur heure jusqu'à la prochaine ouverture de la vue ou un clic sur Synchro.
- **Arrêt de l'application :** le cache est perdu.

### Modèles de données

`JobItem` : un job SQL Server Agent qui lance un package SSIS. Tri par `LastRunDate` décroissante, les jobs sans date à la fin, puis par `Name`.

| Champ | Type | Facultatif | Libellé affiché |
|---|---|---|---|
| `Id` | `Guid` | Non | Id |
| `Name` | `string` | Non | Nom |
| `Description` | `string` | Oui | Description |
| `IsEnabled` | `bool` | Non | Actif (Oui ou Non) |
| `LastStatus` | `JobStatus` | Oui | Statut |
| `LastRunDate` | `DateTime` | Oui | Exécuté le |
| `LastRunDuration` | `TimeSpan` | Oui | Durée (`HH:mm:ss`) |
| `NextRunDate` | `DateTime` | Oui | Planifié |

`LogItem` : la trace d'un composant lors d'une exécution. Tri par `DateTraitement` décroissante.

| Champ | Type | Facultatif | Libellé affiché |
|---|---|---|---|
| `CodeExecution` | `int` | Non | Code |
| `NomApplication` | `string` | Non | Application |
| `NomComposant` | `string` | Non | Composant |
| `DateTraitement` | `DateTime` | Non | Date |
| `Statut` | `LogStatus` | Oui | Statut |
| `Commentaire` | `string` | Non | Commentaire |

### Jeux de données

Données fictives pour la maquette, en attendant les vraies sources.

| Jeu | Nombre | Période | Tri | Statuts |
|---|---|---|---|---|
| Jobs | 50 | 7 jours | Exécuté le, du plus récent au plus ancien | Le jour le plus récent : 1 En cours, 1 Nouvel essai et 3 planifiés non exécutés. Le 2e jour : 1 Annulé et 1 Erreur. Les autres en Succès |
| Logs | 500 | 7 jours | Date, du plus récent au plus ancien | Le 2e jour : 2 Erreur. Environ 4 % en Alerte et 4 % sans statut, répartis sur les 7 jours. Les autres en Succès |

- Répartition des jobs : 7 par jour du 17/12/2026 au 23/12/2026, sauf 8 le 21/12/2026. Les 3 jobs non exécutés, planifiés le 23/12/2026, sont comptés ce jour-là.
- Répartition des logs : 72 par jour du 17/12/2026 au 19/12/2026, puis 71 par jour jusqu'au 23/12/2026.
- Les dates sont fixes. Dans chaque jeu, 25 éléments sont écrits à la main ; les autres sont générés, toujours à l'identique.
- La lecture de chaque jeu dure 2 secondes, pour simuler celle de SQL Server.
- Un job exécuté a toujours une durée, même En cours ou en Nouvel essai.
- Un job planifié non exécuté n'a ni statut, ni Exécuté le, ni Durée, ni log. Il est donc affiché à la fin de la liste, sous « Non exécutés ».
- Nom d'un job : `IMPORT_<objet>`, `COLLECT_<données>` ou `MERGE_<informations>`, comme `IMPORT_FACTURES`. Celui d'un job généré se termine par une ville, comme `IMPORT_FACTURES_LYON`.
- Composant d'un log : `START_PROCESS`, `STOP_PROCESS`, `STEP_<numéro>`, `IMPORT_<objet>` ou `CHECK_<objet>`, comme `CHECK_ADRESSES`.
- Application d'un log : `ZEPHI`, `MOOR`, `FUNJOB` ou `SENTO`.
- Les 2 logs en erreur sont ceux du job en Erreur et du job Annulé.

### Énumérations et constantes

`JobStatus` :

| Valeur | Libellé | Icône | Couleur |
|---|---|---|---|
| `Running` | En cours | `Spinner` | `Running` |
| `Success` | Succès | `Success` | `Success` |
| `Error` | Erreur | `Error` | `Error` |
| `Retry` | Nouvel essai | `Spinner` | `Warning` |
| `Canceled` | Annulé | `Canceled` | `Warning` |
| absent | aucun | aucune : un tiret `-` en texte | `Text` |

`LogStatus` :

| Valeur | Libellé | Icône | Couleur |
|---|---|---|---|
| `Success` | Succès | `Success` | `Success` |
| `Warning` | Alerte | `Warning` | `Warning` |
| `Error` | Erreur | `Error` | `Error` |
| absent | aucun | aucune : un tiret `-` en texte | `Text` |

Les couleurs sont définies dans « Palette de couleurs », les icônes dans « Icônes SVG ».

## Utilisation

1. Copier `DataVerse.exe` dans un dossier accessible en écriture, sur **un seul** PC du réseau.
2. Double-cliquer dessus. La page s'ouvre sur `http://localhost:5000`.
3. Donner aux collègues l'adresse « Sur le réseau » affichée dans la console. Windows peut demander d'autoriser l'accès dans le pare-feu.

Fermer la console arrête l'application pour tout le monde.

| Option | Effet |
|---|---|
| `--urls http://localhost:5000` | N'écouter que sur ce PC |
| `--urls http://0.0.0.0:8080` | Changer de port |
| `--no-browser true` | Ne pas ouvrir le navigateur au démarrage |

### Sauvegarde et mise à jour

- **Sauvegarde :** arrêter l'application, puis copier `dataverse.db`. Le perdre efface seulement les historiques, pas les jobs ni les logs.
- **Mise à jour :** arrêter l'application, puis remplacer l'exe en conservant `dataverse.db`.

### Sécurité

Pour l'instant, il n'y a pas de connexion utilisateur et les échanges se font en HTTP, sans chiffrement. Toute personne du réseau qui a l'adresse peut consulter l'application.

## État actuel

- Les vues Jobs SSIS et Logs applicatifs affichent les jeux de données fictifs, sans le signaler à l'écran.
- L'affichage « SQL Server inaccessible » du tableau « Cas à prévoir » n'existe pas encore.
- La recherche et les historiques n'existent pas encore : rien n'est enregistré dans `dataverse.db`.

## À décider

1. Sur quelle instance SQL Server lire les jobs, et avec quel compte ?
2. Dans quelle base et quelle table sont les logs ? Comment les relier aux jobs ?
3. Peut-on agir sur les jobs (lancer, arrêter, relancer) ou seulement les consulter ?
4. Qui utilise l'application, et faut-il une connexion utilisateur ?
5. L'application doit-elle démarrer avec le PC, sans session ouverte (service Windows) ?
6. Sur quels champs rechercher dans Jobs et dans Logs ?
7. Les historiques sont-ils communs à tous ou propres à chaque utilisateur ? Sans connexion (question 4), l'application ne peut distinguer que les navigateurs.
8. Combien d'entrées garder dans les historiques ?
9. Combien de logs afficher dans « Logs applicatifs », ou sur quelle période ?
