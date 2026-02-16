using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Contracts.Offers;

namespace jobs_marketplace_api.Application.Abstractions;

public interface IJobOfferService
{
    Task<JobOfferResponse> CreateAsync(Guid jobId, CreateJobOfferRequest request);
    Task<JobOfferResponse> GetByIdAsync(Guid id);
    Task<PagedResult<JobOfferResponse>> ListByJobIdAsync(Guid jobId, int page, int pageSize);
    Task<JobOfferResponse> UpdateAsync(Guid id, UpdateJobOfferRequest request);
    Task DeleteAsync(Guid id);
    Task<JobOfferResponse> AcceptAsync(Guid jobId, Guid offerId);
}
