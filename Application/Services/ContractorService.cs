using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Exceptions;
using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Contracts.Contractors;
using Microsoft.Extensions.Caching.Memory;

namespace jobs_marketplace_api.Application.Services;

public sealed class ContractorService(
    IContractorRepository contractorRepository,
    IMemoryCache cache) : IContractorService
{
    public async Task<PagedResult<ContractorResponse>> GetAllAsync(int page, int pageSize)
    {
        (page, pageSize) = Pagination.Normalize(page, pageSize);
        var key = $"contractor:all:{page}:{pageSize}";

        if (cache.TryGetValue(key, out PagedResult<ContractorResponse>? cached) && cached is not null)
        {
            return cached;
        }

        var result = await contractorRepository.ListAsync(page, pageSize);
        var mapped = new PagedResult<ContractorResponse>(
            result.Items.Select(x => new ContractorResponse(x.Id, x.Name, x.Rating)).ToList(),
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

    public async Task<PagedResult<ContractorResponse>> SearchAsync(string term, int page, int pageSize)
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
        var key = $"contractor:search:{term.Trim().ToLowerInvariant()}:{page}:{pageSize}";

        if (cache.TryGetValue(key, out PagedResult<ContractorResponse>? cached) && cached is not null)
        {
            return cached;
        }

        var result = await contractorRepository.SearchAsync(term, page, pageSize);
        var mapped = new PagedResult<ContractorResponse>(
            result.Items.Select(x => new ContractorResponse(x.Id, x.Name, x.Rating)).ToList(),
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

    public async Task<ContractorResponse> GetByIdAsync(int id)
    {
        var key = $"contractor:byid:{id}";
        if (cache.TryGetValue(key, out ContractorResponse? cached) && cached is not null)
        {
            return cached;
        }

        var contractor = await contractorRepository.GetByIdAsync(id)
            ?? throw new NotFoundApiException($"Contractor {id} was not found.");

        var mapped = new ContractorResponse(contractor.Id, contractor.Name, contractor.Rating);
        cache.Set(key, mapped, new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(5),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(20),
            Size = 1
        });

        return mapped;
    }
}
