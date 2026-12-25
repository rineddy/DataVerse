using System.Globalization;
using System.Text;
using DataVerse.Features.Jobs;
using DataVerse.Features.Logs;
using DataVerse.Shared;
using Microsoft.AspNetCore.Connections;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");

// Dans l'exe publié, wwwroot est extrait dans AppContext.BaseDirectory.
// En développement, il reste dans le dossier du projet, qui est la valeur par défaut.
var isPublished = Directory.Exists(Path.Combine(AppContext.BaseDirectory, "wwwroot"));
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = isPublished ? AppContext.BaseDirectory : null,
});

builder.WebHost.UseStaticWebAssets();
if (string.IsNullOrEmpty(builder.Configuration["urls"]))
{
    builder.WebHost.UseUrls(AppExtensions.DefaultUrl);
}

builder.Logging.AddFilter("Microsoft", LogLevel.Warning);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton<Database>();

// Fonctionnalités
builder.Services.AddJobs();
builder.Services.AddLogs();

var app = builder.Build();

app.OpenBrowserOnStart();
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapGet("/", () => Results.Redirect("/jobs"));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

try
{
    app.Run();
}
catch (IOException exception) when (exception.InnerException is AddressInUseException)
{
    Console.Error.WriteLine("Impossible de démarrer : le port est déjà utilisé.");
    Console.Error.WriteLine("DataVerse est peut-être déjà lancé. Sinon, changer de port avec --urls http://0.0.0.0:8080");
    if (!Console.IsInputRedirected)
    {
        Console.Error.WriteLine("Appuyer sur une touche pour fermer.");
        Console.ReadKey(intercept: true);
    }

    Environment.ExitCode = 1;
}
