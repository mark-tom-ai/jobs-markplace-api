using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Domain;

public sealed class Job
{
    public Guid Id { get; init; }
    public int CustomerId { get; init; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Budget { get; set; }
    public required string Description { get; set; }
    public int? AcceptedByContractorId { get; set; }
    public JobStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; set; }
}
