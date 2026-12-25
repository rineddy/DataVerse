namespace DataVerse.Features.Jobs;

/// <summary>Un job SQL Server Agent qui lance un package SSIS.</summary>
public sealed record JobItem
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required bool IsEnabled { get; init; }
    public JobStatus? LastStatus { get; init; }
    public DateTime? LastRunDate { get; init; }
    public TimeSpan? LastRunDuration { get; init; }
    public DateTime? NextRunDate { get; init; }
}

public enum JobStatus
{
    Running,
    Success,
    Error,
    Retry,
    Canceled,
}
