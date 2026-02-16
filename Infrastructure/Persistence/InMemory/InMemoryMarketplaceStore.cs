using System.Collections.Concurrent;
using jobs_marketplace_api.Domain;

namespace jobs_marketplace_api.Infrastructure.Persistence.InMemory;

public sealed class InMemoryMarketplaceStore
{
    public ConcurrentDictionary<int, Customer> Customers { get; } = new();
    public ConcurrentDictionary<int, Contractor> Contractors { get; } = new();
    public ConcurrentDictionary<Guid, Job> Jobs { get; } = new();
    public ConcurrentDictionary<Guid, JobOffer> JobOffers { get; } = new();

    public TextSearchIndex CustomerLastNameIndex { get; } = new();
    public TextSearchIndex ContractorNameIndex { get; } = new();

    public ConcurrentDictionary<int, ConcurrentDictionary<Guid, byte>> JobsByCustomerId { get; } = new();
    public ConcurrentDictionary<Guid, ConcurrentDictionary<Guid, byte>> OffersByJobId { get; } = new();
    public ConcurrentDictionary<int, ConcurrentDictionary<Guid, byte>> OffersByContractorId { get; } = new();
}
