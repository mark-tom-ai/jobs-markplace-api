using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Domain;

namespace jobs_marketplace_api.Infrastructure.Persistence.InMemory;

public sealed class InMemoryCustomerRepository(InMemoryMarketplaceStore store) : ICustomerRepository
{
    public Task SeedAsync(IEnumerable<Customer> customers)
    {
        foreach (var customer in customers)
        {
            store.Customers[customer.Id] = customer;
            store.CustomerLastNameIndex.Upsert(customer.Id, customer.LastName);
        }

        return Task.CompletedTask;
    }

    public Task<Customer?> GetByIdAsync(int id)
    {
        store.Customers.TryGetValue(id, out var customer);
        return Task.FromResult(customer);
    }

    public Task<PagedResult<Customer>> ListAsync(int page, int pageSize)
    {
        var ordered = store.Customers.Values
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ThenBy(x => x.Id)
            .ToList();

        var totalCount = ordered.Count;
        var items = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(new PagedResult<Customer>(items, page, pageSize, totalCount));
    }

    public Task<PagedResult<Customer>> SearchAsync(string term, int page, int pageSize)
    {
        IReadOnlyList<Customer> results;

        if (int.TryParse(term, out var id))
        {
            results = store.Customers.TryGetValue(id, out var customer)
                ? new[] { customer }
                : Array.Empty<Customer>();
        }
        else
        {
            var candidateIds = store.CustomerLastNameIndex.SearchCandidates(term);
            results = candidateIds
                .Select(idValue => store.Customers.GetValueOrDefault(idValue))
                .Where(x => x is not null)
                .Cast<Customer>()
                .Where(x => store.CustomerLastNameIndex.Contains(x.Id, term))
                .OrderBy(x => x.LastName)
                .ThenBy(x => x.FirstName)
                .ToList();
        }

        var totalCount = results.Count;
        var items = results.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(new PagedResult<Customer>(items, page, pageSize, totalCount));
    }
}
