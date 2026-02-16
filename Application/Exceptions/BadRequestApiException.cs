using Microsoft.AspNetCore.Http;

namespace jobs_marketplace_api.Application.Exceptions;

public sealed class BadRequestApiException : ApiException
{
    public BadRequestApiException(string message, IReadOnlyDictionary<string, string[]>? details = null)
        : base(StatusCodes.Status400BadRequest, "bad_request", message, details)
    {
    }
}
