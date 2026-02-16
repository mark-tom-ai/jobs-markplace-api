using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Contracts.Customers;

namespace jobs_marketplace_api.Application.Abstractions;

public interface ICustomerService
{
    Task<PagedResult<CustomerResponse>> GetAllAsync(int page, int pageSize);
    Task<PagedResult<CustomerResponse>> SearchAsync(string term, int page, int pageSize);
    Task<CustomerResponse> GetByIdAsync(int id);
}
