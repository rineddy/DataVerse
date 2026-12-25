namespace DataVerse.Features.Jobs;

/// <summary>Lit les jobs. Données fictives en attendant SQL Server.</summary>
public sealed class JobStore
{
    /// <summary>Simule le temps de lecture de SQL Server.</summary>
    private static readonly TimeSpan SampleDelay = TimeSpan.FromSeconds(2);

    /// <summary>Du plus récent au plus ancien, les jobs non exécutés à la fin.</summary>
    public async Task<IReadOnlyList<JobItem>> GetAllAsync()
    {
        await Task.Delay(SampleDelay);
        return [.. JobSamples.All
            .OrderByDescending(job => job.LastRunDate.HasValue)
            .ThenByDescending(job => job.LastRunDate)
            .ThenBy(job => job.Name, StringComparer.CurrentCulture)];
    }
}
