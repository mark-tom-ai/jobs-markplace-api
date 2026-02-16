using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Domain;

namespace jobs_marketplace_api.Infrastructure.Persistence.InMemory;

public sealed class InMemoryContractorRepository(InMemoryMarketplaceStore store) : IContractorRepository
{
    public Task SeedAsync(IEnumerable<Contractor> contractors)
    {
        foreach (var contractor in contractors)
        {
            store.Contractors[contractor.Id] = contractor;
            store.ContractorNameIndex.Upsert(contractor.Id, contractor.Name);
        }

        return Task.CompletedTask;
    }

    public Task<Contractor?> GetByIdAsync(int id)
    {
        store.Contractors.TryGetValue(id, out var contractor);
        return Task.FromResult(contractor);
    }

    public Task<PagedResult<Contractor>> ListAsync(int page, int pageSize)
    {
        var ordered = store.Contractors.Values
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .ToList();

        var totalCount = ordered.Count;
        var items = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(new PagedResult<Contractor>(items, page, pageSize, totalCount));
    }

    public Task<PagedResult<Contractor>> SearchAsync(string term, int page, int pageSize)
    {
        IReadOnlyList<Contractor> results;

        if (int.TryParse(term, out var id))
        {
            results = store.Contractors.TryGetValue(id, out var contractor)
                ? new[] { contractor }
                : Array.Empty<Contractor>();
        }
        else
        {
            var candidateIds = store.ContractorNameIndex.SearchCandidates(term);
            results = candidateIds
                .Select(idValue => store.Contractors.GetValueOrDefault(idValue))
                .Where(x => x is not null)
                .Cast<Contractor>()
                .Where(x => store.ContractorNameIndex.Contains(x.Id, term))
                .OrderBy(x => x.Name)
                .ToList();
        }

        var totalCount = results.Count;
        var items = results.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(new PagedResult<Contractor>(items, page, pageSize, totalCount));
    }
}
