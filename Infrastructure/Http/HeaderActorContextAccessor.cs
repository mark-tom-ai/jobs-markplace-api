using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Exceptions;
using jobs_marketplace_api.Application.Models;
using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Infrastructure.Http;

public sealed class HeaderActorContextAccessor(IHttpContextAccessor httpContextAccessor) : IActorContextAccessor
{
    public ActorContext GetRequiredActor()
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null)
        {
            throw new BadRequestApiException("Missing HTTP context.");
        }

        var actorTypeRaw = context.Request.Headers["X-Actor-Type"].ToString();
        var actorIdRaw = context.Request.Headers["X-Actor-Id"].ToString();

        if (string.IsNullOrWhiteSpace(actorTypeRaw) || string.IsNullOrWhiteSpace(actorIdRaw))
        {
            throw new BadRequestApiException("Missing required headers X-Actor-Type or X-Actor-Id.");
        }

        if (!Enum.TryParse<ActorType>(actorTypeRaw, true, out var actorType))
        {
            throw new BadRequestApiException("X-Actor-Type must be Customer or Contractor.");
        }

        if (!int.TryParse(actorIdRaw, out var actorId) || actorId <= 0)
        {
            throw new BadRequestApiException("X-Actor-Id must be a positive integer.");
        }

        return new ActorContext(actorType, actorId);
    }
}
