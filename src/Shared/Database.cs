using Microsoft.Data.Sqlite;

namespace DataVerse.Shared;

/// <summary>Accès à <c>dataverse.db</c>, réservé à l'état de l'application. Pas encore utilisé.</summary>
public sealed class Database
{
    // AppContext.BaseDirectory est un dossier temporaire dans l'exe publié : partir du chemin de l'exe.
    private static readonly string FilePath =
        Path.Combine(Path.GetDirectoryName(Environment.ProcessPath)!, "dataverse.db");

    private readonly string _connectionString =
        new SqliteConnectionStringBuilder { DataSource = FilePath }.ToString();

    /// <summary>Ouvre une connexion, à libérer par l'appelant. Le fichier est créé au premier appel.</summary>
    public async Task<SqliteConnection> OpenAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqliteConnection(_connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
