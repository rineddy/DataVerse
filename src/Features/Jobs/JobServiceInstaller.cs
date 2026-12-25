namespace DataVerse.Features.Jobs;

public static class JobServiceInstaller
{
    public static IServiceCollection AddJobs(this IServiceCollection services) =>
        services.AddSingleton<JobStore>();
}
