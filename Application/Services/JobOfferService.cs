using FluentValidation;
using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Exceptions;
using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Contracts.Offers;
using jobs_marketplace_api.Domain;
using jobs_marketplace_api.Domain.Enums;
using jobs_marketplace_api.Infrastructure.Persistence.InMemory;

namespace jobs_marketplace_api.Application.Services;

public sealed class JobOfferService(
    IJobOfferRepository jobOfferRepository,
    IJobRepository jobRepository,
    IContractorRepository contractorRepository,
    IActorContextAccessor actorContextAccessor,
    IValidator<CreateJobOfferRequest> createValidator,
    IValidator<UpdateJobOfferRequest> updateValidator,
    InMemoryOperationCoordinator operationCoordinator) : IJobOfferService
{
    public async Task<JobOfferResponse> CreateAsync(Guid jobId, CreateJobOfferRequest request)
    {
        await createValidator.ValidateAndThrowAsync(request);
        var actor = actorContextAccessor.GetRequiredActor();
        if (actor.ActorType != ActorType.Contractor)
        {
            throw new ForbiddenApiException("Only contractors can create job offers.");
        }

        var contractor = await contractorRepository.GetByIdAsync(actor.ActorId);
        if (contractor is null)
        {
            throw new NotFoundApiException($"Contractor {actor.ActorId} was not found.");
        }

        var job = await jobRepository.GetByIdAsync(jobId)
            ?? throw new NotFoundApiException($"Job {jobId} was not found.");

        if (job.Status != JobStatus.Open)
        {
            throw new ConflictApiException("Offers can only be created for open jobs.");
        }

        var existingOffer = await jobOfferRepository.GetByJobAndContractorAsync(jobId, actor.ActorId);
        if (existingOffer is not null && existingOffer.Status == JobOfferStatus.Pending)
        {
            throw new ConflictApiException("You already have a pending offer for this job.");
        }

        var now = DateTime.UtcNow;
        var offer = new JobOffer
        {
            Id = Guid.NewGuid(),
            JobId = jobId,
            ContractorId = actor.ActorId,
            Price = decimal.Round(request.Price, 2),
            Status = JobOfferStatus.Pending,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await jobOfferRepository.AddAsync(offer);
        return Map(offer);
    }

    public async Task<JobOfferResponse> GetByIdAsync(Guid id)
    {
        var offer = await jobOfferRepository.GetByIdAsync(id)
            ?? throw new NotFoundApiException($"Offer {id} was not found.");
        return Map(offer);
    }

    public async Task<PagedResult<JobOfferResponse>> ListByJobIdAsync(Guid jobId, int page, int pageSize)
    {
        (page, pageSize) = Pagination.Normalize(page, pageSize);
        var _ = await jobRepository.GetByIdAsync(jobId) ?? throw new NotFoundApiException($"Job {jobId} was not found.");
        var result = await jobOfferRepository.ListByJobIdAsync(jobId, page, pageSize);
        return new PagedResult<JobOfferResponse>(
            result.Items.Select(Map).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<JobOfferResponse> UpdateAsync(Guid id, UpdateJobOfferRequest request)
    {
        await updateValidator.ValidateAndThrowAsync(request);
        var actor = actorContextAccessor.GetRequiredActor();
        if (actor.ActorType != ActorType.Contractor)
        {
            throw new ForbiddenApiException("Only contractors can update offers.");
        }

        var offer = await jobOfferRepository.GetByIdAsync(id)
            ?? throw new NotFoundApiException($"Offer {id} was not found.");

        if (offer.ContractorId != actor.ActorId)
        {
            throw new ForbiddenApiException("You can only update your own offers.");
        }

        if (offer.Status != JobOfferStatus.Pending)
        {
            throw new ConflictApiException("Only pending offers can be updated.");
        }

        offer.Price = decimal.Round(request.Price, 2);
        offer.UpdatedAtUtc = DateTime.UtcNow;
        await jobOfferRepository.UpdateAsync(offer);
        return Map(offer);
    }

    public async Task DeleteAsync(Guid id)
    {
        var actor = actorContextAccessor.GetRequiredActor();
        if (actor.ActorType != ActorType.Contractor)
        {
            throw new ForbiddenApiException("Only contractors can delete offers.");
        }

        var offer = await jobOfferRepository.GetByIdAsync(id)
            ?? throw new NotFoundApiException($"Offer {id} was not found.");

        if (offer.ContractorId != actor.ActorId)
        {
            throw new ForbiddenApiException("You can only delete your own offers.");
        }

        if (offer.Status != JobOfferStatus.Pending)
        {
            throw new ConflictApiException("Only pending offers can be deleted.");
        }

        await jobOfferRepository.DeleteAsync(id);
    }

    public async Task<JobOfferResponse> AcceptAsync(Guid jobId, Guid offerId)
    {
        var actor = actorContextAccessor.GetRequiredActor();
        if (actor.ActorType != ActorType.Customer)
        {
            throw new ForbiddenApiException("Only customers can accept offers.");
        }

        lock (operationCoordinator.SyncRoot)
        {
            var job = jobRepository.GetByIdAsync(jobId).GetAwaiter().GetResult()
                ?? throw new NotFoundApiException($"Job {jobId} was not found.");

            if (job.CustomerId != actor.ActorId)
            {
                throw new ForbiddenApiException("You can only accept offers on your own jobs.");
            }

            if (job.Status != JobStatus.Open)
            {
                throw new ConflictApiException("Job is not open for acceptance.");
            }

            var offer = jobOfferRepository.GetByIdAsync(offerId).GetAwaiter().GetResult()
                ?? throw new NotFoundApiException($"Offer {offerId} was not found.");

            if (offer.JobId != jobId)
            {
                throw new BadRequestApiException("Offer does not belong to the provided job.");
            }

            if (offer.Status != JobOfferStatus.Pending)
            {
                throw new ConflictApiException("Only pending offers can be accepted.");
            }

            offer.Status = JobOfferStatus.Accepted;
            offer.UpdatedAtUtc = DateTime.UtcNow;
            jobOfferRepository.UpdateAsync(offer).GetAwaiter().GetResult();

            var peerOffers = jobOfferRepository.ListByJobIdAsync(jobId).GetAwaiter().GetResult();
            foreach (var peer in peerOffers.Where(x => x.Id != offer.Id && x.Status == JobOfferStatus.Pending))
            {
                peer.Status = JobOfferStatus.Rejected;
                peer.UpdatedAtUtc = DateTime.UtcNow;
                jobOfferRepository.UpdateAsync(peer).GetAwaiter().GetResult();
            }

            job.Status = JobStatus.Assigned;
            job.AcceptedByContractorId = offer.ContractorId;
            job.UpdatedAtUtc = DateTime.UtcNow;
            jobRepository.UpdateAsync(job).GetAwaiter().GetResult();
            return Map(offer);
        }
    }

    private static JobOfferResponse Map(JobOffer offer) =>
        new(
            offer.Id,
            offer.JobId,
            offer.ContractorId,
            offer.Price,
            offer.Status,
            offer.CreatedAtUtc,
            offer.UpdatedAtUtc);
}
