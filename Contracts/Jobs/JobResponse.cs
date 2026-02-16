using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Contracts.Jobs;

public sealed record JobResponse(
    Guid Id,
    int CustomerId,
    DateTime StartDate,
    DateTime DueDate,
    decimal Budget,
    string Description,
    int? AcceptedByContractorId,
    JobStatus Status,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
