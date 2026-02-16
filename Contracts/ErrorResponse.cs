namespace jobs_marketplace_api.Contracts;

public sealed record ErrorResponse(string Code, string Message, IReadOnlyDictionary<string, string[]>? Details = null);
