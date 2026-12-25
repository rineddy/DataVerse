#:package Markdig@1.8.0

// Génère SPEC.html à partir de SPEC.md. À lancer depuis la racine du dépôt : dotnet run --file tools/SpecHtml.cs
using System.Text;
using Markdig;
using Markdig.Extensions.AutoIdentifiers;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;

var pipeline = new MarkdownPipelineBuilder()
    .UsePipeTables()
    .UseAutoIdentifiers(AutoIdentifierOptions.GitHub)
    .DisableHtml()
    .Build();
var document = Markdown.Parse(File.ReadAllText("SPEC.md"), pipeline);

var contents = new StringBuilder();
foreach (var heading in document.Descendants<HeadingBlock>().Where(heading => heading.Level is 2 or 3))
{
    contents.Append($"<a class=\"level-{heading.Level}\" href=\"#{heading.GetAttributes().Id}\">{ToInlineHtml(heading)}</a>\n");
}

var html = $$"""
    <!DOCTYPE html>
    <!-- Généré à partir de SPEC.md par tools/SpecHtml.cs : ne pas modifier. -->
    <html lang="fr">
    <head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Spécification - DataVerse</title>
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
    main { width: 100%; max-width: 1100px; padding: 24px 40px 80px; }
    a { color: var(--accent); }
    h1, h2, h3, h4 { line-height: 1.3; }
    h2 { margin-top: 48px; padding-bottom: 6px; border-bottom: 1px solid var(--border); }
    h3 { margin-top: 32px; }
    li { margin: 4px 0; }
    code { padding: 1px 5px; background: var(--surface); border-radius: 4px; font: 14px Consolas, monospace; overflow-wrap: anywhere; }
    pre { padding: 14px 16px; overflow-x: auto; background: var(--surface); border: 1px solid var(--border); border-radius: 8px; }
    pre code { padding: 0; line-height: 1.2; overflow-wrap: normal; }
    table { display: block; overflow-x: auto; border-collapse: collapse; }
    th, td { padding: 6px 12px; border: 1px solid var(--border); text-align: left; vertical-align: top; }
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

File.WriteAllText("SPEC.html", html.ReplaceLineEndings("\n"));

static string ToInlineHtml(HeadingBlock heading)
{
    using var writer = new StringWriter();
    new HtmlRenderer(writer).WriteLeafInline(heading);
    return writer.ToString();
}
