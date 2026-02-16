using FluentAssertions;
using jobs_marketplace_api.Application.Abstractions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace jobs_marketplace_api.Tests;

public sealed class AbstractionResolutionTests
{
    [Fact]
    public void DependencyGraph_ShouldResolve_AllAbstractions()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var scope = factory.Services.CreateScope();
        var provider = scope.ServiceProvider;

        provider.GetRequiredService<ICustomerRepository>().Should().NotBeNull();
        provider.GetRequiredService<IContractorRepository>().Should().NotBeNull();
        provider.GetRequiredService<IJobRepository>().Should().NotBeNull();
        provider.GetRequiredService<IJobOfferRepository>().Should().NotBeNull();
        provider.GetRequiredService<ICustomerService>().Should().NotBeNull();
        provider.GetRequiredService<IContractorService>().Should().NotBeNull();
        provider.GetRequiredService<IJobService>().Should().NotBeNull();
        provider.GetRequiredService<IJobOfferService>().Should().NotBeNull();
        provider.GetRequiredService<IActorContextAccessor>().Should().NotBeNull();
    }
}
