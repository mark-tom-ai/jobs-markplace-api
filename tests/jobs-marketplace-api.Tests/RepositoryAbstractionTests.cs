using FluentAssertions;
using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Domain;
using jobs_marketplace_api.Domain.Enums;
using jobs_marketplace_api.Infrastructure.Persistence.InMemory;

namespace jobs_marketplace_api.Tests;

public sealed class RepositoryAbstractionTests
{
    [Fact]
    public async Task CustomerAndContractorRepositories_ShouldSupportSearchByIdAndPartial()
    {
        var store = new InMemoryMarketplaceStore();
        ICustomerRepository customers = new InMemoryCustomerRepository(store);
        IContractorRepository contractors = new InMemoryContractorRepository(store);

        await customers.SeedAsync(new[]
        {
            new Customer { Id = 1, FirstName = "John", LastName = "Smith" },
            new Customer { Id = 2, FirstName = "Ava", LastName = "Johnson" }
        });

        await contractors.SeedAsync(new[]
        {
            new Contractor { Id = 10, Name = "BlueSky Electrical", Rating = 4.4m },
            new Contractor { Id = 11, Name = "Rapid Plumbing", Rating = 4.8m }
        });

        var customerById = await customers.SearchAsync("1", 1, 25);
        var customerByPartial = await customers.SearchAsync("smi", 1, 25);
        var contractorById = await contractors.SearchAsync("10", 1, 25);
        var contractorByPartial = await contractors.SearchAsync("plumb", 1, 25);
        var allCustomers = await customers.ListAsync(1, 25);
        var allContractors = await contractors.ListAsync(1, 25);

        customerById.Items.Should().ContainSingle(x => x.Id == 1);
        customerByPartial.Items.Should().ContainSingle(x => x.LastName == "Smith");
        contractorById.Items.Should().ContainSingle(x => x.Id == 10);
        contractorByPartial.Items.Should().ContainSingle(x => x.Name.Contains("Plumbing"));
        allCustomers.TotalCount.Should().Be(2);
        allContractors.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task JobAndOfferRepositories_ShouldSupportCrudAndIndexes()
    {
        var store = new InMemoryMarketplaceStore();
        IJobRepository jobs = new InMemoryJobRepository(store);
        IJobOfferRepository offers = new InMemoryJobOfferRepository(store);

        var jobId = Guid.NewGuid();
        var offerId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        await jobs.AddAsync(new Job
        {
            Id = jobId,
            CustomerId = 1,
            StartDate = now,
            DueDate = now.AddDays(2),
            Budget = 1000m,
            Description = "Test",
            Status = JobStatus.Open,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        });

        await offers.AddAsync(new JobOffer
        {
            Id = offerId,
            JobId = jobId,
            ContractorId = 101,
            Price = 950m,
            Status = JobOfferStatus.Pending,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        });

        var listedJobs = await jobs.ListAsync(1, 25, 1, JobStatus.Open);
        var listedOffers = await offers.ListByJobIdAsync(jobId, 1, 25);
        var byJobAndContractor = await offers.GetByJobAndContractorAsync(jobId, 101);

        listedJobs.Items.Should().ContainSingle(x => x.Id == jobId);
        listedOffers.Items.Should().ContainSingle(x => x.Id == offerId);
        byJobAndContractor.Should().NotBeNull();

        await offers.DeleteAsync(offerId);
        await jobs.DeleteAsync(jobId);

        (await offers.GetByIdAsync(offerId)).Should().BeNull();
        (await jobs.GetByIdAsync(jobId)).Should().BeNull();
    }
}
