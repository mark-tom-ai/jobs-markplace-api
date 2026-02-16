using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Exceptions;
using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Contracts.Customers;
using Microsoft.Extensions.Caching.Memory;

namespace jobs_marketplace_api.Application.Services;

public sealed class CustomerService(
    ICustomerRepository customerRepository,
    IMemoryCache cache) : ICustomerService
{
    public async Task<PagedResult<CustomerResponse>> GetAllAsync(int page, int pageSize)
    {
        (page, pageSize) = Pagination.Normalize(page, pageSize);
        var key = $"customer:all:{page}:{pageSize}";

        if (cache.TryGetValue(key, out PagedResult<CustomerResponse>? cached) && cached is not null)
        {
            return cached;
        }

        var result = await customerRepository.ListAsync(page, pageSize);
        var mapped = new PagedResult<CustomerResponse>(
            result.Items.Select(x => new CustomerResponse(x.Id, x.FirstName, x.LastName)).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);

        cache.Set(key, mapped, new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(5),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(20),
            Size = 1
        });

        return mapped;
    }

    public async Task<PagedResult<CustomerResponse>> SearchAsync(string term, int page, int pageSize)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            throw new BadRequestApiException("Search term is required.");
        }

        if (term.Length > 100)
        {
            throw new BadRequestApiException("Search term exceeds max length of 100.");
        }

        (page, pageSize) = Pagination.Normalize(page, pageSize);
        var key = $"customer:search:{term.Trim().ToLowerInvariant()}:{page}:{pageSize}";

        if (cache.TryGetValue(key, out PagedResult<CustomerResponse>? cached) && cached is not null)
        {
            return cached;
        }

        var result = await customerRepository.SearchAsync(term, page, pageSize);
        var mapped = new PagedResult<CustomerResponse>(
            result.Items.Select(x => new CustomerResponse(x.Id, x.FirstName, x.LastName)).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);

        cache.Set(key, mapped, new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(5),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(20),
            Size = 1
        });

        return mapped;
    }

    public async Task<CustomerResponse> GetByIdAsync(int id)
    {
        var key = $"customer:byid:{id}";
        if (cache.TryGetValue(key, out CustomerResponse? cached) && cached is not null)
        {
            return cached;
        }

        var customer = await customerRepository.GetByIdAsync(id)
            ?? throw new NotFoundApiException($"Customer {id} was not found.");

        var mapped = new CustomerResponse(customer.Id, customer.FirstName, customer.LastName);
        cache.Set(key, mapped, new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(5),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(20),
            Size = 1
        });

        return mapped;
    }
}
