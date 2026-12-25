namespace DataVerse.Features.Logs;

/// <summary>Lit les logs. Données fictives en attendant SQL Server.</summary>
public sealed class LogStore
{
    /// <summary>Simule le temps de lecture de SQL Server.</summary>
    private static readonly TimeSpan SampleDelay = TimeSpan.FromSeconds(2);

    /// <summary>Du plus récent au plus ancien.</summary>
    public async Task<IReadOnlyList<LogItem>> GetAllAsync()
    {
        await Task.Delay(SampleDelay);
        return [.. LogSamples.All.OrderByDescending(log => log.DateTraitement)];
    }
}
