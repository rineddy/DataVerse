namespace DataVerse.Shared;

/// <summary>Garde en mémoire la dernière liste lue. Commun à tous les utilisateurs, donc utilisable en parallèle.</summary>
public sealed class SyncedListCache<T>(Func<Task<IReadOnlyList<T>>> readSource)
{
    private readonly Lock _lock = new();
    private SyncedList<T>? _current;
    private Task<SyncedList<T>>? _runningSync;

    /// <summary>Donne la liste en mémoire, ou lit la source s'il n'y en a pas encore.</summary>
    public Task<SyncedList<T>> GetAsync()
    {
        lock (_lock)
        {
            return _current is { } current ? Task.FromResult(current) : SyncAsync();
        }
    }

    /// <summary>Relit la source. Les demandes simultanées partagent la même lecture.</summary>
    public Task<SyncedList<T>> SyncAsync()
    {
        lock (_lock)
        {
            // Task.Run : la lecture ne doit pas dépendre du navigateur qui l'a demandée.
            return _runningSync ??= Task.Run(ReadAsync);
        }
    }

    private async Task<SyncedList<T>> ReadAsync()
    {
        try
        {
            var list = new SyncedList<T>(await readSource(), DateTime.Now);
            lock (_lock)
            {
                _current = list;
            }

            return list;
        }
        finally
        {
            lock (_lock)
            {
                _runningSync = null;
            }
        }
    }
}
