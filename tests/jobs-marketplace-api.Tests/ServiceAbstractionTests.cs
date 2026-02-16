using FluentAssertions;
using FluentValidation;
using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Application.Services;
using jobs_marketplace_api.Application.Validation;
using jobs_marketplace_api.Contracts.Jobs;
using jobs_marketplace_api.Contracts.Offers;
using jobs_marketplace_api.Domain;
using jobs_marketplace_api.Domain.Enums;
using jobs_marketplace_api.Infrastructure.Persistence.InMemory;
using Microsoft.Extensions.Caching.Memory;

namespace jobs_marketplace_api.Tests;

public sealed class ServiceAbstractionTests
{
    [Fact]
    public async Task CustomerAndContractorServices_ShouldSearchUsingAbstractions()
    {
        var store = new InMemoryMarketplaceStore();
        ICustomerRepository customerRepository = new InMemoryCustomerRepository(store);
        IContractorRepository contractorRepository = new InMemoryContractorRepository(store);
        var cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 1000 });
        ICustomerService customerService = new CustomerService(customerRepository, cache);
        IContractorService contractorService = new ContractorService(contractorRepository, cache);

        await customerRepository.SeedAsync(new[] { new Customer { Id = 1, FirstName = "John", LastName = "Smith" } });
        await contractorRepository.SeedAsync(new[] { new Contractor { Id = 101, Name = "Rapid Plumbing", Rating = 4.8m } });

        var customerResult = await customerService.SearchAsync("smi", 1, 25);
        var contractorResult = await contractorService.SearchAsync("plumb", 1, 25);
        var allCustomers = await customerService.GetAllAsync(1, 25);
        var allContractors = await contractorService.GetAllAsync(1, 25);

        customerResult.Items.Should().ContainSingle(x => x.Id == 1);
        contractorResult.Items.Should().ContainSingle(x => x.Id == 101);
        allCustomers.TotalCount.Should().BeGreaterThan(0);
        allContractors.TotalCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task JobAndOfferServices_ShouldApplyAcceptanceWorkflow()
    {
        var store = new InMemoryMarketplaceStore();
        IJobRepository jobRepository = new InMemoryJobRepository(store);
        IJobOfferRepository offerRepository = new InMemoryJobOfferRepository(store);
        ICustomerRepository customerRepository = new InMemoryCustomerRepository(store);
        IContractorRepository contractorRepository = new InMemoryContractorRepository(store);
        var operationCoordinator = new InMemoryOperationCoordinator();

        await customerRepository.SeedAsync(new[] { new Customer { Id = 1, FirstName = "John", LastName = "Smith" } });
        await contractorRepository.SeedAsync(new[]
        {
            new Contractor { Id = 101, Name = "Rapid Plumbing", Rating = 4.8m },
            new Contractor { Id = 102, Name = "BlueSky Electrical", Rating = 4.5m }
        });

        IJobService jobService = new JobService(
            jobRepository,
            customerRepository,
            new FakeActorContextAccessor(new ActorContext(ActorType.Customer, 1)),
            new CreateJobRequestValidator(),
            new UpdateJobRequestValidator());

        var createdJob = await jobService.CreateAsync(new CreateJobRequest
        {
            StartDate = DateTime.UtcNow.Date,
            DueDate = DateTime.UtcNow.Date.AddDays(2),
            Budget = 1000m,
            Description = "New job"
        });

        IJobOfferService contractor101OfferService = new JobOfferService(
            offerRepository,
            jobRepository,
            contractorRepository,
            new FakeActorContextAccessor(new ActorContext(ActorType.Contractor, 101)),
            new CreateJobOfferRequestValidator(),
            new UpdateJobOfferRequestValidator(),
            operationCoordinator);

        IJobOfferService contractor102OfferService = new JobOfferService(
            offerRepository,
            jobRepository,
            contractorRepository,
            new FakeActorContextAccessor(new ActorContext(ActorType.Contractor, 102)),
            new CreateJobOfferRequestValidator(),
            new UpdateJobOfferRequestValidator(),
            operationCoordinator);

        var offer101 = await contractor101OfferService.CreateAsync(createdJob.Id, new CreateJobOfferRequest { Price = 950m });
        var offer102 = await contractor102OfferService.CreateAsync(createdJob.Id, new CreateJobOfferRequest { Price = 900m });

        IJobOfferService customerOfferService = new JobOfferService(
            offerRepository,
            jobRepository,
            contractorRepository,
            new FakeActorContextAccessor(new ActorContext(ActorType.Customer, 1)),
            new CreateJobOfferRequestValidator(),
            new UpdateJobOfferRequestValidator(),
            operationCoordinator);

        var accepted = await customerOfferService.AcceptAsync(createdJob.Id, offer102.Id);
        var allOffers = await customerOfferService.ListByJobIdAsync(createdJob.Id, 1, 25);
        var jobAfterAccept = await jobService.GetByIdAsync(createdJob.Id);

        accepted.Status.Should().Be(JobOfferStatus.Accepted);
        allOffers.Items.Should().Contain(x => x.Id == offer102.Id && x.Status == JobOfferStatus.Accepted);
        allOffers.Items.Should().Contain(x => x.Id == offer101.Id && x.Status == JobOfferStatus.Rejected);
        jobAfterAccept.Status.Should().Be(JobStatus.Assigned);
        jobAfterAccept.AcceptedByContractorId.Should().Be(102);
    }

    private sealed class FakeActorContextAccessor(ActorContext actorContext) : IActorContextAccessor
    {
        public ActorContext GetRequiredActor() => actorContext;
    }
}
