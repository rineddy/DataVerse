#:package Microsoft.Playwright@1.*
#:property PublishAot=false

// Prend les captures d'écran de SPEC.html dans tools/captures/, avec l'application lancée sur un autre port et Microsoft Edge, puis régénère la doc HTML.
// À lancer depuis la racine du dépôt : dotnet run --file tools/RefreshHtmlAndCaptures.cs
using System.Diagnostics;
using Microsoft.Playwright;

const string Url = "http://localhost:5099";
const string Folder = "tools/captures";

Directory.CreateDirectory(Folder);
using var app = Process.Start("dotnet", ["run", "--project", "src", "--no-launch-profile", "--", "--urls", Url, "--no-browser", "true"]);
try
{
    await WaitForAppAsync();

    using var playwright = await Playwright.CreateAsync();
    await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge" });
    // Taille-L, avec les 3 colonnes possibles.
    var page = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1400, Height = 700 }, ReducedMotion = ReducedMotion.Reduce });

    await OpenAsync(page, "/jobs");
    await SaveAsync(page, "jobs");

    await OpenAsync(page, "/logs");
    await SaveAsync(page, "logs");

    await OpenAsync(page, "/jobs/5f0c1a52-0000-4000-8000-000000000007");
    await SaveDetailAsync(page, "job-detail");

    await OpenAsync(page, "/logs/119");
    await SaveDetailAsync(page, "log-detail");

    await OpenAsync(page, "/jobs?from=2026-12-21&to=2026-12-22");
    await page.Locator(".period-button").ClickAsync();
    var button = await GetBoxAsync(page.Locator(".period-button"));
    var calendar = await GetBoxAsync(page.Locator(".calendar"));
    var right = Math.Max(button.X + button.Width, calendar.X + calendar.Width);
    await SaveAsync(page, "calendar", new()
    {
        X = calendar.X - 8,
        Y = button.Y - 8,
        Width = right - calendar.X + 16,
        Height = calendar.Y + calendar.Height - button.Y + 16,
    });
}
finally
{
    app.Kill(entireProcessTree: true);
}

// Les captures sont intégrées dans SPEC.html.
using var htmlGeneration = Process.Start("dotnet", ["run", "--file", "tools/RefreshHtml.cs"]);
await htmlGeneration.WaitForExitAsync();
return htmlGeneration.ExitCode;

async Task WaitForAppAsync()
{
    using var client = new HttpClient();
    for (var attempt = 0; attempt < 120; attempt++)
    {
        if (app.HasExited)
        {
            break;
        }

        try
        {
            using var response = await client.GetAsync(Url);
            return;
        }
        catch (HttpRequestException)
        {
            await Task.Delay(500);
        }
    }

    throw new InvalidOperationException("L'application n'a pas démarré.");
}

// La liste apparaît à la fin de la première lecture, quand la page est interactive.
static async Task OpenAsync(IPage page, string address)
{
    await page.GotoAsync(Url + address);
    await page.Locator(".list-section").First.WaitForAsync();
    await page.WaitForTimeoutAsync(500);
}

// Le panneau, sans le vide sous le lien Fermer.
static async Task SaveDetailAsync(IPage page, string name)
{
    var panel = await GetBoxAsync(page.Locator(".detail-panel"));
    var close = await GetBoxAsync(page.Locator(".detail-panel").GetByText("Fermer"));
    await SaveAsync(page, name, new() { X = panel.X, Y = panel.Y, Width = panel.Width, Height = close.Y + close.Height + 20 - panel.Y });
}

static async Task SaveAsync(IPage page, string name, Clip? clip = null)
{
    await page.ScreenshotAsync(new() { Path = $"{Folder}/{name}.png", Clip = clip });
    Console.WriteLine($"{Folder}/{name}.png");
}

static async Task<LocatorBoundingBoxResult> GetBoxAsync(ILocator locator) =>
    await locator.BoundingBoxAsync() ?? throw new InvalidOperationException("Élément invisible.");
