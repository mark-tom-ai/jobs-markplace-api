using System.Collections.Concurrent;
using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Domain;

namespace jobs_marketplace_api.Infrastructure.Persistence.InMemory;

public sealed class InMemoryJobOfferRepository(InMemoryMarketplaceStore store) : IJobOfferRepository
{
    public Task AddAsync(JobOffer offer)
    {
        store.JobOffers[offer.Id] = offer;
        var byJob = store.OffersByJobId.GetOrAdd(offer.JobId, _ => new ConcurrentDictionary<Guid, byte>());
        byJob.TryAdd(offer.Id, 0);

        var byContractor = store.OffersByContractorId.GetOrAdd(offer.ContractorId, _ => new ConcurrentDictionary<Guid, byte>());
        byContractor.TryAdd(offer.Id, 0);
        return Task.CompletedTask;
    }

    public Task<JobOffer?> GetByIdAsync(Guid id)
    {
        store.JobOffers.TryGetValue(id, out var offer);
        return Task.FromResult(offer);
    }

    public Task<PagedResult<JobOffer>> ListByJobIdAsync(Guid jobId, int page, int pageSize)
    {
        var items = GetByJobIdInternal(jobId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToList();

        var totalCount = items.Count;
        var paged = items.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(new PagedResult<JobOffer>(paged, page, pageSize, totalCount));
    }

    public Task<IReadOnlyList<JobOffer>> ListByJobIdAsync(Guid jobId)
    {
        return Task.FromResult((IReadOnlyList<JobOffer>)GetByJobIdInternal(jobId).ToList());
    }

    public Task<JobOffer?> GetByJobAndContractorAsync(Guid jobId, int contractorId)
    {
        var offer = GetByJobIdInternal(jobId).FirstOrDefault(x => x.ContractorId == contractorId);
        return Task.FromResult(offer);
    }

    public Task UpdateAsync(JobOffer offer)
    {
        store.JobOffers[offer.Id] = offer;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        if (!store.JobOffers.TryRemove(id, out var offer))
        {
            return Task.CompletedTask;
        }

        if (store.OffersByJobId.TryGetValue(offer.JobId, out var byJob))
        {
            byJob.TryRemove(id, out _);
        }

        if (store.OffersByContractorId.TryGetValue(offer.ContractorId, out var byContractor))
        {
            byContractor.TryRemove(id, out _);
        }

        return Task.CompletedTask;
    }

    private IEnumerable<JobOffer> GetByJobIdInternal(Guid jobId)
    {
        if (!store.OffersByJobId.TryGetValue(jobId, out var offerIds))
        {
            return Enumerable.Empty<JobOffer>();
        }

        return offerIds.Keys
            .Select(id => store.JobOffers.GetValueOrDefault(id))
            .Where(x => x is not null)
            .Cast<JobOffer>();
    }
}
