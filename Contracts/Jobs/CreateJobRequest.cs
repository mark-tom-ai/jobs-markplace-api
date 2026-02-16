namespace jobs_marketplace_api.Contracts.Jobs;

public sealed class CreateJobRequest
{
    public DateTime StartDate { get; init; }
    public DateTime DueDate { get; init; }
    public decimal Budget { get; init; }
    public required string Description { get; init; }
}
