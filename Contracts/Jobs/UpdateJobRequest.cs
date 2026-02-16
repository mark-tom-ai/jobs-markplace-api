using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Contracts.Jobs;

public sealed class UpdateJobRequest
{
    public DateTime StartDate { get; init; }
    public DateTime DueDate { get; init; }
    public decimal Budget { get; init; }
    public required string Description { get; init; }
    public JobStatus Status { get; init; } = JobStatus.Open;
}
