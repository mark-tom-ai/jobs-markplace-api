namespace jobs_marketplace_api.Infrastructure.Persistence.InMemory;

public sealed class InMemoryOperationCoordinator
{
    public object SyncRoot { get; } = new();
}
