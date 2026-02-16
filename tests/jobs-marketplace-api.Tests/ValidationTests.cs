using FluentAssertions;
using jobs_marketplace_api.Application.Validation;
using jobs_marketplace_api.Contracts.Jobs;
using jobs_marketplace_api.Contracts.Offers;

namespace jobs_marketplace_api.Tests;

public sealed class ValidationTests
{
    [Fact]
    public void CreateJobRequestValidator_Should_Fail_WhenDueDateBeforeStartDate()
    {
        var validator = new CreateJobRequestValidator();
        var request = new CreateJobRequest
        {
            StartDate = new DateTime(2026, 2, 20),
            DueDate = new DateTime(2026, 2, 19),
            Budget = 100,
            Description = "Test job"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "DueDate");
    }

    [Fact]
    public void UpdateJobRequestValidator_Should_Fail_WhenBudgetInvalid()
    {
        var validator = new UpdateJobRequestValidator();
        var request = new UpdateJobRequest
        {
            StartDate = new DateTime(2026, 2, 20),
            DueDate = new DateTime(2026, 2, 21),
            Budget = 0,
            Description = "Test job"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Budget");
    }

    [Fact]
    public void CreateOfferValidator_Should_Fail_WhenPriceInvalid()
    {
        var validator = new CreateJobOfferRequestValidator();
        var result = validator.Validate(new CreateJobOfferRequest { Price = 0 });
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateOfferValidator_Should_Pass_WhenPriceValid()
    {
        var validator = new UpdateJobOfferRequestValidator();
        var result = validator.Validate(new UpdateJobOfferRequest { Price = 123.45m });
        result.IsValid.Should().BeTrue();
    }
}
