using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Domain;

namespace jobs_marketplace_api.Application.Abstractions;

public interface IJobOfferRepository
{
    Task AddAsync(JobOffer offer);
    Task<JobOffer?> GetByIdAsync(Guid id);
    Task<PagedResult<JobOffer>> ListByJobIdAsync(Guid jobId, int page, int pageSize);
    Task<IReadOnlyList<JobOffer>> ListByJobIdAsync(Guid jobId);
    Task<JobOffer?> GetByJobAndContractorAsync(Guid jobId, int contractorId);
    Task UpdateAsync(JobOffer offer);
    Task DeleteAsync(Guid id);
}
