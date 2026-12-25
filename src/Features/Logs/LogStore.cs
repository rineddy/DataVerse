using DataVerse.Shared;

namespace DataVerse.Features.Logs;

/// <summary>Lit les logs et garde la dernière lecture en mémoire. Données fictives en attendant SQL Server.</summary>
public sealed class LogStore
{
    /// <summary>Simule le temps de lecture de SQL Server.</summary>
    private static readonly TimeSpan SampleDelay = TimeSpan.FromSeconds(2);

    private readonly SyncedListCache<LogItem> _cache = new(ReadAllAsync);

    /// <summary>Donne les logs en mémoire, ou les lit la première fois.</summary>
    public Task<SyncedList<LogItem>> GetAsync() => _cache.GetAsync();

    /// <summary>Relit les logs, même s'ils sont déjà en mémoire.</summary>
    public Task<SyncedList<LogItem>> SyncAsync() => _cache.SyncAsync();

    /// <summary>Du plus récent au plus ancien.</summary>
    private static async Task<IReadOnlyList<LogItem>> ReadAllAsync()
    {
        await Task.Delay(SampleDelay);
        return [.. LogSamples.All.OrderByDescending(log => log.DateTraitement)];
    }
}
