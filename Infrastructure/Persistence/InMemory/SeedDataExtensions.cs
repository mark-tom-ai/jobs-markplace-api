using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Domain;
using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Infrastructure.Persistence.InMemory;

public static class SeedDataExtensions
{
    public static async Task SeedAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var customers = scope.ServiceProvider.GetRequiredService<ICustomerRepository>();
        var contractors = scope.ServiceProvider.GetRequiredService<IContractorRepository>();
        var jobs = scope.ServiceProvider.GetRequiredService<IJobRepository>();
        var offers = scope.ServiceProvider.GetRequiredService<IJobOfferRepository>();

        await customers.SeedAsync(new[]
        {
            new Customer { Id = 1, FirstName = "John", LastName = "Smith" },
            new Customer { Id = 2, FirstName = "Ava", LastName = "Smiley" },
            new Customer { Id = 3, FirstName = "Liam", LastName = "Johnson" },
            new Customer { Id = 4, FirstName = "Mia", LastName = "Williams" },
            new Customer { Id = 5, FirstName = "Noah", LastName = "Brown" }
        });

        await contractors.SeedAsync(new[]
        {
            new Contractor { Id = 101, Name = "Rapid Plumbing Co", Rating = 4.7m },
            new Contractor { Id = 102, Name = "BlueSky Electrical", Rating = 4.4m },
            new Contractor { Id = 103, Name = "Prime Roofing LLC", Rating = 4.9m }
        });

        var seedJobId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var seedOfferId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        await jobs.AddAsync(new Job
        {
            Id = seedJobId,
            CustomerId = 1,
            StartDate = DateTime.UtcNow.Date,
            DueDate = DateTime.UtcNow.Date.AddDays(10),
            Budget = 2500m,
            Description = "Kitchen sink and pipe replacement",
            AcceptedByContractorId = null,
            Status = JobStatus.Open,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });

        await offers.AddAsync(new JobOffer
        {
            Id = seedOfferId,
            JobId = seedJobId,
            ContractorId = 101,
            Price = 2400m,
            Status = JobOfferStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });
    }
}
