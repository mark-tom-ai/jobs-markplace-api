using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Domain;

namespace jobs_marketplace_api.Application.Abstractions;

public interface IContractorRepository
{
    Task SeedAsync(IEnumerable<Contractor> contractors);
    Task<Contractor?> GetByIdAsync(int id);
    Task<PagedResult<Contractor>> ListAsync(int page, int pageSize);
    Task<PagedResult<Contractor>> SearchAsync(string term, int page, int pageSize);
}
