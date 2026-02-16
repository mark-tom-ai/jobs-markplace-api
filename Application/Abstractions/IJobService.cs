using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Contracts.Jobs;
using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Application.Abstractions;

public interface IJobService
{
    Task<JobResponse> CreateAsync(CreateJobRequest request);
    Task<JobResponse> GetByIdAsync(Guid id);
    Task<PagedResult<JobResponse>> ListAsync(int page, int pageSize, int? customerId, JobStatus? status);
    Task<JobResponse> UpdateAsync(Guid id, UpdateJobRequest request);
    Task DeleteAsync(Guid id);
}
