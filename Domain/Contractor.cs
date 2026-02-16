namespace jobs_marketplace_api.Domain;

public sealed class Contractor
{
    public int Id { get; init; }
    public required string Name { get; set; }
    public decimal Rating { get; set; }
}
