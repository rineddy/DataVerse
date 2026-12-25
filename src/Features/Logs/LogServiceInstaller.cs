namespace DataVerse.Features.Logs;

public static class LogServiceInstaller
{
    public static IServiceCollection AddLogs(this IServiceCollection services) =>
        services.AddSingleton<LogStore>();
}
