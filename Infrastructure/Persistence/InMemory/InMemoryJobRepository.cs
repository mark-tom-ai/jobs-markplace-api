using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Domain;
using jobs_marketplace_api.Domain.Enums;
using System.Collections.Concurrent;

namespace jobs_marketplace_api.Infrastructure.Persistence.InMemory;

public sealed class InMemoryJobRepository(InMemoryMarketplaceStore store) : IJobRepository
{
    public Task AddAsync(Job job)
    {
        store.Jobs[job.Id] = job;
        var jobsByCustomer = store.JobsByCustomerId.GetOrAdd(job.CustomerId, _ => new ConcurrentDictionary<Guid, byte>());
        jobsByCustomer.TryAdd(job.Id, 0);
        return Task.CompletedTask;
    }

    public Task<Job?> GetByIdAsync(Guid id)
    {
        store.Jobs.TryGetValue(id, out var job);
        return Task.FromResult(job);
    }

    public Task<PagedResult<Job>> ListAsync(int page, int pageSize, int? customerId, JobStatus? status)
    {
        var query = store.Jobs.Values.AsEnumerable();
        if (customerId.HasValue)
        {
            query = query.Where(x => x.CustomerId == customerId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        var ordered = query.OrderByDescending(x => x.CreatedAtUtc).ToList();
        var totalCount = ordered.Count;
        var items = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(new PagedResult<Job>(items, page, pageSize, totalCount));
    }

    public Task UpdateAsync(Job job)
    {
        store.Jobs[job.Id] = job;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        if (!store.Jobs.TryRemove(id, out var job))
        {
            return Task.CompletedTask;
        }

        if (store.JobsByCustomerId.TryGetValue(job.CustomerId, out var jobs))
        {
            jobs.TryRemove(id, out _);
        }

        return Task.CompletedTask;
    }
}
