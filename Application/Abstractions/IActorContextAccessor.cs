using jobs_marketplace_api.Application.Models;

namespace jobs_marketplace_api.Application.Abstractions;

public interface IActorContextAccessor
{
    ActorContext GetRequiredActor();
}
