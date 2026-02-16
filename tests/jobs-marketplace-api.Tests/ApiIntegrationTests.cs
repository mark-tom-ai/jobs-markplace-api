using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace jobs_marketplace_api.Tests;

public sealed class ApiIntegrationTests
{
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    public async Task SearchCustomers_ByRoute_ShouldReturnResults()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/customers/smi?page=1&pageSize=25");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<PagedResult<CustomerDto>>(_jsonOptions);
        payload.Should().NotBeNull();
        payload!.Items.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetAllCustomers_AndContractors_ShouldReturnResults()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var customersResponse = await client.GetAsync("/api/customers/all?page=1&pageSize=25");
        customersResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var customersPayload = await customersResponse.Content.ReadFromJsonAsync<PagedResult<CustomerDto>>(_jsonOptions);
        customersPayload.Should().NotBeNull();
        customersPayload!.Items.Should().NotBeEmpty();

        var contractorsResponse = await client.GetAsync("/api/contractors/all?page=1&pageSize=25");
        contractorsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var contractorsPayload = await contractorsResponse.Content.ReadFromJsonAsync<PagedResult<ContractorDto>>(_jsonOptions);
        contractorsPayload.Should().NotBeNull();
        contractorsPayload!.Items.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateJob_AsContractor_ShouldReturnForbidden()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Actor-Type", "Contractor");
        client.DefaultRequestHeaders.Add("X-Actor-Id", "101");

        var response = await client.PostAsJsonAsync("/api/jobs", new
        {
            startDate = DateTime.UtcNow.Date,
            dueDate = DateTime.UtcNow.Date.AddDays(1),
            budget = 1000,
            description = "Forbidden test"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task AcceptOffer_ShouldAssignJobAndRejectPeers()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var contractorClient = factory.CreateClient();
        contractorClient.DefaultRequestHeaders.Add("X-Actor-Type", "Contractor");
        contractorClient.DefaultRequestHeaders.Add("X-Actor-Id", "102");

        var createOfferResponse = await contractorClient.PostAsJsonAsync(
            "/api/jobs/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa/offers",
            new { price = 2300m });

        createOfferResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdOffer = await createOfferResponse.Content.ReadFromJsonAsync<JobOfferDto>(_jsonOptions);
        createdOffer.Should().NotBeNull();

        using var customerClient = factory.CreateClient();
        customerClient.DefaultRequestHeaders.Add("X-Actor-Type", "Customer");
        customerClient.DefaultRequestHeaders.Add("X-Actor-Id", "1");

        var acceptResponse = await customerClient.PostAsync(
            $"/api/jobs/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa/offers/{createdOffer!.Id}/accept",
            null);

        acceptResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var acceptedOffer = await acceptResponse.Content.ReadFromJsonAsync<JobOfferDetailsDto>(_jsonOptions);
        acceptedOffer.Should().NotBeNull();
        acceptedOffer!.Status.Should().Be("Accepted");

        var jobResponse = await customerClient.GetAsync("/api/jobs/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        jobResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var job = await jobResponse.Content.ReadFromJsonAsync<JobDto>(_jsonOptions);
        job!.Status.Should().Be("Assigned");
        job.AcceptedByContractorId.Should().Be(102);

        var offersResponse = await customerClient.GetAsync("/api/jobs/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa/offers?page=1&pageSize=25");
        offersResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var offersPayload = await offersResponse.Content.ReadFromJsonAsync<PagedResult<JobOfferDetailsDto>>(_jsonOptions);
        offersPayload.Should().NotBeNull();
        offersPayload!.Items.Should().Contain(x => x.Id == createdOffer.Id && x.Status == "Accepted");
        offersPayload.Items.Should().Contain(x => x.Id == Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") && x.Status == "Rejected");
    }

    private sealed class PagedResult<T>
    {
        public required IReadOnlyList<T> Items { get; init; }
        public int Page { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
    }

    private sealed class CustomerDto
    {
        public int Id { get; init; }
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
    }

    private sealed class ContractorDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal Rating { get; init; }
    }

    private sealed class JobOfferDto
    {
        public Guid Id { get; init; }
    }

    private sealed class JobOfferDetailsDto
    {
        public Guid Id { get; init; }
        public string Status { get; init; } = string.Empty;
    }

    private sealed class JobDto
    {
        public string Status { get; init; } = string.Empty;
        public int? AcceptedByContractorId { get; init; }
    }
}
