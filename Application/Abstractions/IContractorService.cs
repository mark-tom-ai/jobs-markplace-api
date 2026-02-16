using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Contracts.Contractors;

namespace jobs_marketplace_api.Application.Abstractions;

public interface IContractorService
{
    Task<PagedResult<ContractorResponse>> GetAllAsync(int page, int pageSize);
    Task<PagedResult<ContractorResponse>> SearchAsync(string term, int page, int pageSize);
    Task<ContractorResponse> GetByIdAsync(int id);
}
