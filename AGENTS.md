# DataVerse

Application intranet Blazor Server (.NET 10, C# 14, SQLite), distribuée en un seul exe.

## Spécification

`SPEC.md` est la spécification : il dit ce que l'application doit faire. Ce fichier dit comment elle est construite.

- Lire `SPEC.md` avant toute évolution fonctionnelle.
- Quand le comportement attendu change, mettre à jour `SPEC.md` d'abord, puis le code.
- Si le code et la spécification se contredisent, le signaler à l'utilisateur au lieu de choisir.
- Ne pas trancher seul un point *(provisoire)* ou listé dans « À décider » : poser la question.

### Générer la doc HTML

`SPEC.html` et `AGENTS.html` sont générés à partir de `SPEC.md` et `AGENTS.md` par `tools/RefreshHtml.cs` : ne pas les modifier.

- **Commande :** `dotnet run --file tools/RefreshHtml.cs`, depuis la racine du dépôt.
- **Automatique :** un hook met la doc à jour si `SPEC.md` ou `AGENTS.md` a changé :
  - Claude Code : `.claude/settings.json`, après chaque action.
  - Gemini : `.gemini/settings.json`, à la fin de chaque réponse.
  - Copilot : `.github/hooks/refresh-html.json`, à la fin de chaque réponse.
- **À la main :** après une modification de `SPEC.md` ou de `AGENTS.md` faite sans terminal agentique, ou après une modification de `tools/RefreshHtml.cs`, que les hooks ne détectent pas.
- **Mise en page :** elle se change dans `tools/RefreshHtml.cs`, en respectant ces règles :
  - La page prend toute la largeur de la fenêtre.
  - Les premières colonnes des tableaux ont la largeur de leur contenu (`fit-content`), avec un maximum de 40 % du tableau.
  - La dernière colonne des tableaux prend le reste de la largeur.
  - Les dessins des icônes en caractères sont remplacés par des SVG de 64 × 64 px, tracés d'après le tableau « Icônes SVG ».
  - Les maquettes des écrans en caractères sont remplacées par les captures de `tools/captures/`, intégrées en base64.
- **Captures :** après un changement visible de l'interface, les refaire avec `dotnet run --file tools/RefreshHtmlAndCaptures.cs` (Microsoft Edge requis). L'outil compile et lance lui-même l'application, sur le port 5099, puis régénère la doc HTML. Fermer d'abord l'application si elle tourne depuis `src`.

## Commandes

Prérequis : SDK .NET 10. Le code est dans `src/` ; les commandes se lancent depuis la racine du dépôt.

| Tâche du projet | Configuration | Débogueur | Commande |
|---|---|---|---|
| **Compiler** | Debug | Non | `dotnet build src` |
| **Développer** | Debug | Non, mais rechargement à chaud | `dotnet watch --project src --non-interactive` |
| **Déboguer** | Debug | **Oui** | Aucune : passer par VS Code ou Visual Studio |
| **Lancer sans débogueur** | Debug | Non | `dotnet run --project src` |
| **Publier** | **Release** | Non | `dotnet publish src -c Release -o publish` |
| **Refaire la doc HTML** | Sans objet | Non | `dotnet run --file tools/RefreshHtml.cs` |
| **Refaire la doc HTML et les captures** | Sans objet | Non | `dotnet run --file tools/RefreshHtmlAndCaptures.cs` |

- **Développer :** l'application est sur `http://localhost:5000`, selon `src/Properties/launchSettings.json`. La laisser tourner au lieu de publier et relancer à chaque changement.
- **Publier :** fermer d'abord l'application si elle tourne depuis `publish`.

Il n'y a pas de tests automatisés.

### Utiliser un terminal agentique (Claude, Gemini, Copilot)

Lancer `claude`, `gemini` ou `copilot` depuis la racine du dépôt, puis taper la demande.

| Tâche du projet | Taper votre demande |
|---|---|
| **Compiler** | `Compiler` |
| **Développer** | `Développer` |
| **Déboguer** | Aucune : passer par VS Code ou Visual Studio |
| **Lancer sans débogueur** | `Lancer` |
| **Publier** | `Publier` |
| **Refaire la doc HTML** | `Refaire la doc` |
| **Refaire la doc HTML et les captures** | `Refaire la doc et les captures` |

- **Pour l'agent :** ces mots désignent les commandes du premier tableau. Exécuter `Développer` et `Lancer` en arrière-plan, car elles ne se terminent pas.
- **Consignes :** Claude Code (2.1.277 ou plus récent) et Copilot lisent `AGENTS.md` seuls ; Gemini le lit grâce à `.gemini/settings.json`. Ne pas créer de `CLAUDE.md` : Claude Code le lirait à la place de `AGENTS.md`.
- **Gemini et Copilot :** accepter le hook du projet si l'outil le demande. S'il ne se lance pas, taper `Refaire la doc` après une modification de `SPEC.md` ou de `AGENTS.md`.

### Utiliser VS Code

Ouvrir `DataVerse.code-workspace`, et non le dossier, pour avoir ces tâches.

| Tâche du projet | Raccourci | Menu |
|---|---|---|
| **Compiler** | `Ctrl+Maj+B` | Terminal → Run Build Task… |
| **Développer** | Aucun | Terminal → Run Task… → Développer |
| **Déboguer** | `F5` | Run → Start Debugging |
| **Lancer sans débogueur** | `Ctrl+F5` | Run → Run Without Debugging |
| **Publier** | Aucun | Terminal → Run Task… → Publier |
| **Refaire la doc HTML et les captures** | Aucun | Terminal → Run Task… → Refaire la doc HTML et les captures |

### Utiliser Visual Studio

Ouvrir `DataVerse.slnx` avec Visual Studio 2026, nécessaire pour .NET 10.

| Tâche du projet | Raccourci | Menu |
|---|---|---|
| **Compiler** | `Ctrl+Maj+B` | Build → Build Solution |
| **Développer** | Aucun | Aucun : taper la commande dans View → Terminal |
| **Déboguer** | `F5` | Debug → Start Debugging |
| **Lancer sans débogueur** | `Ctrl+F5` | Debug → Start Without Debugging |
| **Publier** | Aucun | Build → Publish DataVerse, profil `Publier`, bouton Publish |
| **Refaire la doc HTML et les captures** | Aucun | Sélectionner le projet `RefreshHtmlAndCaptures`, puis Build → Build RefreshHtmlAndCaptures |

- **Commande à taper :** celle du premier tableau, depuis la racine du dépôt.
- **Publier :** le profil est `src/Properties/PublishProfiles/Publier.pubxml`. Il donne le même résultat que la commande.
- **Refaire la doc et les captures :** `tools/RefreshHtmlAndCaptures.csproj` est un projet sans code, dans le dossier `Documentation` de l'Explorateur de solutions. Le compiler lance l'outil. `DataVerse.slnx` l'exclut de la compilation de la solution, pour que `Ctrl+Maj+B` ne le lance pas.

## Contraintes techniques

- Le projet doit pouvoir s'ouvrir avec VS Code (`DataVerse.code-workspace`) et Visual Studio (`DataVerse.slnx`). Ces deux fichiers restent à la racine du dépôt.
- La publication doit produire **uniquement** `publish\DataVerse.exe`.
- L'interface s'écrit en C# avec Blazor : pas de React ni de JavaScript maison. Seule exception : la configuration de la reconnexion dans `App.razor`.

## Architecture : vertical slices

Les chemins ci-dessous sont relatifs à `src/`.

- Une fonctionnalité = un dossier `Features/Xxx/` : page, modèle, stockage et `<Modèle>ServiceInstaller.cs` avec `AddXxx()`, appelé dans `Program.cs`.
- Une fonctionnalité n'utilise jamais directement le code d'une autre, et `Shared` ne dépend d'aucune fonctionnalité. Seule exception : les liens du menu, écrits dans `SideBar.razor`.
- Chaque fonctionnalité crée et utilise ses propres tables.
- Ne mettre dans `Shared/` que ce qui sert à plusieurs fonctionnalités ou au démarrage. Préférer un peu de duplication à une mauvaise dépendance.
- Pas de MediatR ni d'un fichier par opération.

| Chemin | Rôle |
|---|---|
| `Program.cs` | Configuration, démarrage, liste des fonctionnalités |
| `Features/Jobs/`, `Features/Logs/` | Les vues Jobs et Logs |
| `Shared/App.razor`, `Shared/Routes.razor` | Squelette HTML et choix de la page |
| `Shared/MainLayout.razor`, `Shared/SideBar.razor` | Les colonnes et le menu |
| `Shared/DetailPanel.razor`, `Shared/DetailPanelContent.razor` | Colonne du détail, placée par `MainLayout` à droite de la liste, et son contenu, figé pendant la fermeture |
| `Shared/SelectableList.razor`, `Shared/SelectableRow.razor` | Liste défilante et ses lignes, avec sélection au clavier |
| `Shared/StatusBadge.razor` | Statut avec icône et couleur |
| `Shared/MissingValue.razor`, `Shared/DateFormats.cs` | Tiret d'un champ absent, formats de date |
| `Shared/SyncedListCache.cs`, `Shared/SyncedList.cs` | Dernière liste lue et son heure, gardées en mémoire pour tous les utilisateurs |
| `Shared/SyncButton.razor` | Bouton Synchro, avec l'heure de la dernière lecture |
| `Shared/PeriodPicker.razor` | Bouton de période et son calendrier, pour les filtres |
| `Shared/SynchroIndicator.razor` | Barre de progression affichée sous le bouton Synchro pendant la lecture d'une liste |
| `Shared/NotFoundPage.razor` | Page des adresses inconnues |
| `Shared/IconShapes.cs`, `Shared/IconOnly.razor` | Tracés des icônes, copiés de « Icônes SVG » dans `SPEC.md`, et leur affichage |
| `Shared/Database.cs` | Accès à `dataverse.db` (SQLite), réservé à l'état de l'application, comme les historiques. Pas encore utilisé. Les jobs et les logs viennent de SQL Server |
| `Shared/AppExtensions.cs` | Adresses affichées, ouverture du navigateur |
| `wwwroot/app.css` | Styles |
| `wwwroot/favicon.svg` | Icône de l'onglet du navigateur |
| `DataVerse.ico` | Icône de l'exe : `favicon.svg` converti en images de 16 à 256 px. À refaire si le dessin change |

`JobSamples` et `LogSamples` contiennent les jeux de données fictifs de `SPEC.md`. `JobStore` et `LogStore` les lisent, en attendant la vraie source, et gardent le résultat dans un `SyncedListCache`.

### Ajouter une fonctionnalité

1. La décrire dans `SPEC.md`.
2. Créer son dossier dans `Features/`, sur le modèle de `Features/Jobs/`.
3. Appeler sa méthode `AddXxx()` dans `Program.cs`.
4. Ajouter son lien dans `Shared/SideBar.razor`.

### Pages

- Une page s'affiche dans le MainPanel et remplit le DetailPanel avec `<DetailPanel IsOpen="...">`, toujours présent mais ouvert seulement si un élément est sélectionné.
- L'élément sélectionné vient de l'adresse (`@page "/jobs/{Id:guid}"`), pas d'une variable du composant.

## Règles de nommage

Le code est en anglais ; les textes affichés, les commentaires et la documentation sont en français.

| Élément | Règle | Exemple |
|---|---|---|
| Dossier d'une fonctionnalité | PascalCase, au pluriel si elle gère une liste | `Features/Jobs/` |
| Espace de noms | Suit le dossier | `DataVerse.Features.Jobs` |
| Page | `<Modèle>Page.razor` | `JobPage.razor` |
| Déclaration des services | `<Modèle>ServiceInstaller.cs`, méthode `Add<Fonctionnalité>()` | `JobServiceInstaller.cs`, `AddJobs()` |
| Modèle | `<Modèle>Item` | `JobItem`, `LogItem` |
| Accès aux données | `<Modèle>Store`, sans `Item` | `JobStore`, `LogStore` |
| Adresse | kebab-case, en anglais | `/jobs`, `/scheduled-tasks` |
| Type, méthode, propriété, constante | PascalCase | `GetAll`, `DefaultUrl` |
| Paramètre, variable locale | camelCase | `job` |
| Champ privé | `_camelCase` | `_jobs` |
| Interface | Préfixe `I` | `IJobSource` |
| Méthode asynchrone | Suffixe `Async` | `LoadAsync` |
| Énumération | Singulier, valeurs en PascalCase | `JobStatus.Running` |
| Booléen | Se lit comme une affirmation | `IsRunning`, `HasErrors` |
| Classe CSS | kebab-case | `detail-panel` |
| Table SQLite | PascalCase, au pluriel ; colonnes en PascalCase | `Jobs`, `StartedAt` |

- Un fichier par type, au nom du type. Exception : une petite énumération peut rester avec le modèle qui l'utilise.
- Pas d'abréviations, sauf les usuelles (`Id`, `Url`).
- Éviter `Shared`, `Common`, `Helper` ou `Manager` dans un nom de type ou de fonctionnalité : dire ce que fait le code.

## Pièges

- **Exe unique :** les cibles `EmbedWebFiles` et `RemoveLooseWebFiles` de `DataVerse.csproj` embarquent `wwwroot` et le manifeste, que le SDK copie sinon à côté de l'exe. Elles utilisent des cibles internes du SDK (`_ComputeFilesToBundle`, `_PublishStaticWebAssetsTargetPath`). Après une modification du `.csproj` ou un changement de SDK, tester l'exe copié **seul** dans un dossier vide : à côté des fichiers web, un exe incomplet semble fonctionner.
- **Profil de publication :** Visual Studio ne définit pas `_IsPublishing`, donc `Publier.pubxml` recopie les réglages de publication de `DataVerse.csproj`. Modifier les deux ensemble.
- **Lancement dans VS Code :** la configuration de `F5` et `Ctrl+F5` reste dans `.vscode/launch.json`. Dans `DataVerse.code-workspace`, VS Code ne transmet pas de dossier à l'extension C#, et le lancement échoue.
- **Chemins :** `AppContext.BaseDirectory` est le dossier temporaire d'extraction de l'exe publié. Les données persistantes vont à côté de l'exe, via `Environment.ProcessPath`.
- **Base de données :** il n'y a pas de système de migration : toute modification d'une table existante doit prévoir les bases déjà déployées.
- **Synchronisation :** pour rafraîchir tous les navigateurs, un service singleton expose un événement. Un composant abonné doit utiliser `InvokeAsync` et se désabonner dans `Dispose`.
