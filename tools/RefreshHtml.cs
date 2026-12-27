#:package Markdig@1.8.0

// Génère SPEC.html et AGENTS.html à partir de SPEC.md et AGENTS.md. À lancer depuis la racine du dépôt : dotnet run --file tools/RefreshHtml.cs
// Avec « -- --if-changed », pour les hooks : seulement les pages plus anciennes que leur fichier .md.
using System.Net;
using System.Text;
using Markdig;
using Markdig.Extensions.AutoIdentifiers;
using Markdig.Extensions.Tables;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

var pipeline = new MarkdownPipelineBuilder()
    .UsePipeTables()
    .UseAutoIdentifiers(AutoIdentifierOptions.GitHub)
    .DisableHtml()
    .Build();

foreach (var (fileName, pageTitle) in new[] { ("SPEC", "Spécification"), ("AGENTS", "Guide de développement") })
{
    if (args.Contains("--if-changed") && File.GetLastWriteTimeUtc($"{fileName}.html") > File.GetLastWriteTimeUtc($"{fileName}.md"))
    {
        continue;
    }

    var document = Markdown.Parse(File.ReadAllText($"{fileName}.md"), pipeline);

    // Pour le CSS : la dernière colonne des tableaux prend le reste de la largeur.
    foreach (var table in document.Descendants<Table>())
    {
        table.GetAttributes().AddProperty("style", $"--other-columns: {((TableRow)table[0]).Count - 1}");
    }

    // Les dessins des icônes en caractères sont remplacés par des SVG, d'après la colonne « Tracé » du tableau des icônes.
    var iconShapes = document.Descendants<Table>()
        .Where(table => GetCellText(table, 0, 2) == "Tracé")
        .SelectMany(table => table.Skip(1).Cast<TableRow>())
        .ToDictionary(row => GetText(row[0]), row => GetText(row[2]));
    foreach (var drawing in document.Descendants<FencedCodeBlock>().Where(IsIconDrawing).ToList())
    {
        var figures = drawing.Lines.Lines[0].ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(name => $"<figure><svg viewBox=\"0 0 16 16\" aria-hidden=\"true\"><path d=\"{WebUtility.HtmlEncode(iconShapes[name])}\"/></svg><figcaption>{WebUtility.HtmlEncode(name)}</figcaption></figure>");
        var parent = drawing.Parent!;
        parent[parent.IndexOf(drawing)] = new HtmlBlock(null) { Lines = new($"<div class=\"icons\">{string.Concat(figures)}</div>") };
    }

    // Les maquettes en caractères sont remplacées par les captures prises par tools/RefreshHtmlAndCaptures.cs, d'après le titre qui les précède.
    var screens = new Dictionary<string, string>
    {
        ["Jobs SSIS"] = "jobs",
        ["Calendrier de la période"] = "calendar",
        ["Détail du Job"] = "job-detail",
        ["Logs applicatifs"] = "logs",
        ["Détail du Log"] = "log-detail",
    };
    var title = "";
    foreach (var block in document.ToList())
    {
        if (block is HeadingBlock heading)
        {
            title = GetText(heading);
        }
        else if (block is FencedCodeBlock && screens.TryGetValue(title, out var screen))
        {
            var image = Convert.ToBase64String(File.ReadAllBytes($"tools/captures/{screen}.png"));
            document[document.IndexOf(block)] = new HtmlBlock(null) { Lines = new($"<img class=\"screen\" alt=\"Capture : {WebUtility.HtmlEncode(title)}\" src=\"data:image/png;base64,{image}\">") };
        }
    }

    var contents = new StringBuilder();
    foreach (var heading in document.Descendants<HeadingBlock>().Where(heading => heading.Level is 2 or 3))
    {
        contents.Append($"<a class=\"level-{heading.Level}\" href=\"#{heading.GetAttributes().Id}\">{ToInlineHtml(heading)}</a>\n");
    }

    var html = $$"""
        <!DOCTYPE html>
        <!-- Généré à partir de {{fileName}}.md par tools/RefreshHtml.cs : ne pas modifier. -->
        <html lang="fr">
        <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>{{pageTitle}} - DataVerse</title>
        <style>
        :root { color-scheme: dark; --background: #121212; --surface: #1b1d20; --border: #3a3d42; --text: #ffffff; --muted: #a0a6b0; --accent: #8ab8ff; }
        * { box-sizing: border-box; }
        html { scroll-padding-top: 16px; }
        body { display: grid; grid-template-columns: 280px minmax(0, 1fr); margin: 0; background: var(--background); color: var(--text); font: 16px/1.6 "Segoe UI", sans-serif; }
        nav { position: sticky; top: 0; height: 100vh; padding: 20px 12px; overflow-y: auto; background: var(--surface); border-right: 1px solid var(--border); }
        nav a { display: block; padding: 3px 12px; border-radius: 6px; text-decoration: none; }
        nav a:hover { background: var(--border); }
        nav .level-2 { margin-top: 8px; font-weight: 600; }
        nav .level-3 { padding-left: 28px; color: var(--muted); }
        main { min-width: 0; padding: 24px 40px 80px; }
        a { color: var(--accent); }
        h1, h2, h3, h4 { line-height: 1.3; }
        h2 { margin-top: 48px; padding-bottom: 6px; border-bottom: 1px solid var(--border); }
        h3 { margin-top: 32px; }
        li { margin: 4px 0; }
        code { padding: 1px 5px; background: var(--surface); border-radius: 4px; font: 14px Consolas, monospace; overflow-wrap: anywhere; }
        pre { padding: 14px 16px; overflow-x: auto; background: var(--surface); border: 1px solid var(--border); border-radius: 8px; }
        pre code { padding: 0; line-height: 1.2; overflow-wrap: normal; }
        .screen { display: block; max-width: 100%; margin: 24px 0; border: 1px solid var(--border); border-radius: 8px; }
        .icons { display: flex; flex-wrap: wrap; gap: 24px; margin: 24px 0; }
        .icons figure { width: 96px; margin: 0; text-align: center; }
        .icons svg { width: 64px; height: 64px; fill: none; stroke: currentColor; stroke-width: 2; stroke-linecap: round; stroke-linejoin: round; }
        /* Grille : les traits sont le fond du tableau, visible entre les cellules */
        table { display: grid; grid-template-columns: repeat(var(--other-columns), fit-content(40%)) minmax(160px, 1fr); gap: 1px; overflow-x: auto; background: var(--border); border: 1px solid var(--border); }
        thead, tbody, tr { display: grid; grid-column: 1 / -1; grid-template-columns: subgrid; gap: inherit; }
        th, td { padding: 6px 12px; background: var(--background); text-align: left; }
        th { background: var(--surface); }
        @media (width < 900px) { body { display: block; } nav { position: static; height: auto; max-height: 40vh; } main { padding: 16px; } }
        @media print { :root { color-scheme: light; --background: #fff; --surface: #f4f4f4; --border: #ccc; --text: #000; --muted: #555; --accent: #1f5fbf; } body { display: block; } nav { display: none; } }
        </style>
        </head>
        <body>
        <nav aria-label="Sommaire">
        {{contents}}</nav>
        <main>
        {{document.ToHtml(pipeline)}}</main>
        </body>
        </html>

        """;

    File.WriteAllText($"{fileName}.html", html.ReplaceLineEndings("\n"));
}

// Un dessin d'icônes contient des lignes de 16 points ou dièses par icône.
static bool IsIconDrawing(FencedCodeBlock block) =>
    block.Lines.ToString().Split('\n').Any(line => line.Length >= 16 && line.All(character => character is '.' or '#' or ' '));

static string GetCellText(Table table, int row, int column) =>
    table[row] is TableRow cells && cells.Count > column ? GetText(cells[column]) : "";

static string GetText(Block block) =>
    string.Concat((block is LeafBlock leaf ? leaf.Inline!.Descendants<LeafInline>() : block.Descendants<LeafInline>()).Select(inline => inline is CodeInline code ? code.Content : inline.ToString()));

static string ToInlineHtml(HeadingBlock heading)
{
    using var writer = new StringWriter();
    new HtmlRenderer(writer).WriteLeafInline(heading);
    return writer.ToString();
}
