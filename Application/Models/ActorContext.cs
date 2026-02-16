using jobs_marketplace_api.Domain.Enums;

namespace jobs_marketplace_api.Application.Models;

public sealed record ActorContext(ActorType ActorType, int ActorId);
