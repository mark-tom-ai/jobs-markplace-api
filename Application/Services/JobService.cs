using FluentValidation;
using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Exceptions;
using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Contracts.Jobs;
using jobs_marketplace_api.Domain;
using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Application.Services;

public sealed class JobService(
    IJobRepository jobRepository,
    ICustomerRepository customerRepository,
    IActorContextAccessor actorContextAccessor,
    IValidator<CreateJobRequest> createValidator,
    IValidator<UpdateJobRequest> updateValidator) : IJobService
{
    public async Task<JobResponse> CreateAsync(CreateJobRequest request)
    {
        await createValidator.ValidateAndThrowAsync(request);
        var actor = actorContextAccessor.GetRequiredActor();

        if (actor.ActorType != ActorType.Customer)
        {
            throw new ForbiddenApiException("Only customers can create jobs.");
        }

        var customer = await customerRepository.GetByIdAsync(actor.ActorId);
        if (customer is null)
        {
            throw new NotFoundApiException($"Customer {actor.ActorId} was not found.");
        }

        var now = DateTime.UtcNow;
        var job = new Job
        {
            Id = Guid.NewGuid(),
            CustomerId = actor.ActorId,
            StartDate = request.StartDate,
            DueDate = request.DueDate,
            Budget = decimal.Round(request.Budget, 2),
            Description = request.Description.Trim(),
            AcceptedByContractorId = null,
            Status = JobStatus.Open,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await jobRepository.AddAsync(job);
        return Map(job);
    }

    public async Task<JobResponse> GetByIdAsync(Guid id)
    {
        var job = await jobRepository.GetByIdAsync(id)
            ?? throw new NotFoundApiException($"Job {id} was not found.");
        return Map(job);
    }

    public async Task<PagedResult<JobResponse>> ListAsync(int page, int pageSize, int? customerId, JobStatus? status)
    {
        (page, pageSize) = Pagination.Normalize(page, pageSize);
        var result = await jobRepository.ListAsync(page, pageSize, customerId, status);
        return new PagedResult<JobResponse>(
            result.Items.Select(Map).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<JobResponse> UpdateAsync(Guid id, UpdateJobRequest request)
    {
        await updateValidator.ValidateAndThrowAsync(request);
        var actor = actorContextAccessor.GetRequiredActor();
        if (actor.ActorType != ActorType.Customer)
        {
            throw new ForbiddenApiException("Only customers can update jobs.");
        }

        var job = await jobRepository.GetByIdAsync(id)
            ?? throw new NotFoundApiException($"Job {id} was not found.");

        if (job.CustomerId != actor.ActorId)
        {
            throw new ForbiddenApiException("You can only update your own jobs.");
        }

        if (job.Status == JobStatus.Assigned && request.Status == JobStatus.Open)
        {
            throw new ConflictApiException("Assigned jobs cannot be reopened.");
        }

        job.StartDate = request.StartDate;
        job.DueDate = request.DueDate;
        job.Budget = decimal.Round(request.Budget, 2);
        job.Description = request.Description.Trim();
        job.Status = request.Status;
        job.UpdatedAtUtc = DateTime.UtcNow;

        await jobRepository.UpdateAsync(job);
        return Map(job);
    }

    public async Task DeleteAsync(Guid id)
    {
        var actor = actorContextAccessor.GetRequiredActor();
        if (actor.ActorType != ActorType.Customer)
        {
            throw new ForbiddenApiException("Only customers can delete jobs.");
        }

        var job = await jobRepository.GetByIdAsync(id)
            ?? throw new NotFoundApiException($"Job {id} was not found.");

        if (job.CustomerId != actor.ActorId)
        {
            throw new ForbiddenApiException("You can only delete your own jobs.");
        }

        if (job.Status != JobStatus.Open)
        {
            throw new ConflictApiException("Only open jobs can be deleted.");
        }

        await jobRepository.DeleteAsync(id);
    }

    private static JobResponse Map(Job job) =>
        new(
            job.Id,
            job.CustomerId,
            job.StartDate,
            job.DueDate,
            job.Budget,
            job.Description,
            job.AcceptedByContractorId,
            job.Status,
            job.CreatedAtUtc,
            job.UpdatedAtUtc);
}
