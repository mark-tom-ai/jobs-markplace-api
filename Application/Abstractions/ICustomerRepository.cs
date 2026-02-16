using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Domain;

namespace jobs_marketplace_api.Application.Abstractions;

public interface ICustomerRepository
{
    Task SeedAsync(IEnumerable<Customer> customers);
    Task<Customer?> GetByIdAsync(int id);
    Task<PagedResult<Customer>> ListAsync(int page, int pageSize);
    Task<PagedResult<Customer>> SearchAsync(string term, int page, int pageSize);
}
