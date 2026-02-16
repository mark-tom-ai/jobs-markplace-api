using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Domain;

public sealed class JobOffer
{
    public Guid Id { get; init; }
    public Guid JobId { get; init; }
    public int ContractorId { get; init; }
    public decimal Price { get; set; }
    public JobOfferStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; set; }
}
