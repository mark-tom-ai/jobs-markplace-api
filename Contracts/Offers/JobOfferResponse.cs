using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Contracts.Offers;

public sealed record JobOfferResponse(
    Guid Id,
    Guid JobId,
    int ContractorId,
    decimal Price,
    JobOfferStatus Status,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
