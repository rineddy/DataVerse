#:package Microsoft.Playwright@1.*
#:property PublishAot=false

// Prend les captures d'écran de SPEC.html dans tools/captures/, avec l'application lancée sur un autre port et Microsoft Edge, puis régénère la doc HTML.
// À lancer depuis la racine du dépôt : dotnet run --file tools/RefreshHtmlAndCaptures.cs
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using Microsoft.Playwright;

const string Url = "http://localhost:5099";
const string Folder = "tools/captures";

Console.OutputEncoding = Encoding.UTF8;
if (!await BuildAppAsync())
{
    return 1;
}

Directory.CreateDirectory(Folder);
using var app = Process.Start("dotnet", ["run", "--project", "src", "--no-build", "--no-launch-profile", "--", "--urls", Url, "--no-browser", "true"]);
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

// Compile à part, pour remplacer les erreurs de MSBuild par un message clair si l'application tourne déjà.
static async Task<bool> BuildAppAsync()
{
    // Sans nouvel essai de copie, l'échec est immédiat. Sans processus persistants, la lecture de la sortie se termine avec la compilation.
    var startInfo = new ProcessStartInfo("dotnet", ["build", "src", "-nodeReuse:false", "-p:UseSharedCompilation=false", "-p:CopyRetryCount=0"])
    {
        RedirectStandardOutput = true,
        StandardOutputEncoding = Encoding.UTF8,
    };
    using var build = Process.Start(startInfo)!;
    var output = await build.StandardOutput.ReadToEndAsync();
    await build.WaitForExitAsync();
    if (build.ExitCode == 0)
    {
        return true;
    }

    // Codes de MSBuild pour un fichier impossible à copier. « error : » fait apparaître le message dans la liste d'erreurs de Visual Studio.
    var isCopyBlocked = output.Contains("MSB3021") || output.Contains("MSB3027");
    Console.WriteLine(isCopyBlocked && FindRunningApp() is { } processId
        ? $"RefreshHtmlAndCaptures : error : DataVerse est déjà lancé depuis src (processus {processId}) et bloque la compilation. Fermer l'application, puis recommencer."
        : output);
    return false;
}

// Seule l'application lancée depuis src bloque la compilation, pas l'exe publié.
static int? FindRunningApp()
{
    var folder = Path.GetFullPath("src/bin") + Path.DirectorySeparatorChar;
    return Process.GetProcessesByName("DataVerse")
        .FirstOrDefault(process => GetPath(process)?.StartsWith(folder, StringComparison.OrdinalIgnoreCase) == true)?.Id;
}

static string? GetPath(Process process)
{
    try
    {
        return process.MainModule?.FileName;
    }
    catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
    {
        // Processus d'un autre utilisateur, ou terminé entre-temps.
        return null;
    }
}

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
