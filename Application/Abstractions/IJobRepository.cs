using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Domain;
using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Application.Abstractions;

public interface IJobRepository
{
    Task AddAsync(Job job);
    Task<Job?> GetByIdAsync(Guid id);
    Task<PagedResult<Job>> ListAsync(int page, int pageSize, int? customerId, JobStatus? status);
    Task UpdateAsync(Job job);
    Task DeleteAsync(Guid id);
}
