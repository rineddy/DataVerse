using DataVerse.Shared;

namespace DataVerse.Features.Jobs;

/// <summary>Lit les jobs et garde la dernière lecture en mémoire. Données fictives en attendant SQL Server.</summary>
public sealed class JobStore
{
    /// <summary>Simule le temps de lecture de SQL Server.</summary>
    private static readonly TimeSpan SampleDelay = TimeSpan.FromSeconds(2);

    private readonly SyncedListCache<JobItem> _cache = new(ReadAllAsync);

    /// <summary>Donne les jobs en mémoire, ou les lit la première fois.</summary>
    public Task<SyncedList<JobItem>> GetAsync() => _cache.GetAsync();

    /// <summary>Relit les jobs, même s'ils sont déjà en mémoire.</summary>
    public Task<SyncedList<JobItem>> SyncAsync() => _cache.SyncAsync();

    /// <summary>Du plus récent au plus ancien, les jobs non exécutés à la fin.</summary>
    private static async Task<IReadOnlyList<JobItem>> ReadAllAsync()
    {
        await Task.Delay(SampleDelay);
        return [.. JobSamples.All
            .OrderByDescending(job => job.LastRunDate.HasValue)
            .ThenByDescending(job => job.LastRunDate)
            .ThenBy(job => job.Name, StringComparer.CurrentCulture)];
    }
}
