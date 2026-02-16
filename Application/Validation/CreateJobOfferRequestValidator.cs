using FluentValidation;
using jobs_marketplace_api.Contracts.Offers;

namespace jobs_marketplace_api.Application.Validation;

public sealed class CreateJobOfferRequestValidator : AbstractValidator<CreateJobOfferRequest>
{
    public CreateJobOfferRequestValidator()
    {
        RuleFor(x => x.Price).GreaterThan(0);
    }
}
