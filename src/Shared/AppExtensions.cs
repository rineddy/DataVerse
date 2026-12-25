using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace DataVerse.Shared;

/// <summary>Adresses affichées dans la console et ouverture du navigateur au démarrage.</summary>
public static class AppExtensions
{
    public const string DefaultUrl = "http://0.0.0.0:5000";

    /// <summary>Temps laissé à un onglet déjà ouvert pour se reconnecter avant d'en ouvrir un autre.</summary>
    private static readonly TimeSpan ReconnectionDelay = TimeSpan.FromSeconds(4);

    public static void OpenBrowserOnStart(this WebApplication app)
    {
        var localTabConnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        app.Use((context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/_blazor") && IsFromThisComputer(context.Connection))
            {
                localTabConnected.TrySetResult();
            }

            return next(context);
        });

        app.Lifetime.ApplicationStarted.Register(() =>
        {
            var localUrl = ShowAddresses(app.Urls);
            if (!app.Configuration.GetValue("no-browser", false))
            {
                _ = OpenBrowserUnlessConnectedAsync(localUrl, localTabConnected.Task, app.Lifetime.ApplicationStopping);
            }
        });
    }

    private static bool IsFromThisComputer(ConnectionInfo connection) =>
        connection.RemoteIpAddress is { } remote
        && (IPAddress.IsLoopback(remote) || remote.Equals(connection.LocalIpAddress));

    private static string ShowAddresses(ICollection<string> urls)
    {
        var addresses = urls.Select(url => BindingAddress.Parse(url)).ToList();
        var first = addresses[0];
        var localUrl = $"{first.Scheme}://{(IsAnyHost(first.Host) ? "localhost" : first.Host)}:{first.Port}";

        Console.WriteLine();
        Console.WriteLine("DataVerse est démarré.");
        Console.WriteLine($"  Sur ce PC      : {localUrl}");
        foreach (var address in addresses.Where(address => IsAnyHost(address.Host)))
        {
            foreach (var ipAddress in GetNetworkAddresses())
            {
                Console.WriteLine($"  Sur le réseau  : {address.Scheme}://{ipAddress}:{address.Port}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Fermer cette fenêtre arrête l'application pour tout le monde.");
        return localUrl;
    }

    private static bool IsAnyHost(string host) => host is "0.0.0.0" or "[::]" or "*" or "+";

    /// <summary>Adresses IPv4 des cartes reliées à un réseau, sans les cartes virtuelles isolées.</summary>
    private static IEnumerable<IPAddress> GetNetworkAddresses() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(network => network.OperationalStatus == OperationalStatus.Up)
            .Select(network => network.GetIPProperties())
            .Where(properties => properties.GatewayAddresses.Count > 0)
            .SelectMany(properties => properties.UnicastAddresses)
            .Select(unicast => unicast.Address)
            .Where(address => address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(address))
            .Distinct();

    private static async Task OpenBrowserUnlessConnectedAsync(string url, Task localTabConnected, CancellationToken stopping)
    {
        var delay = Task.Delay(ReconnectionDelay, stopping);
        if (await Task.WhenAny(localTabConnected, delay) == localTabConnected || stopping.IsCancellationRequested)
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true })?.Dispose();
        }
        catch (Win32Exception)
        {
            Console.WriteLine($"Le navigateur ne s'est pas ouvert. Ouvrir cette adresse : {url}");
        }
    }
}
