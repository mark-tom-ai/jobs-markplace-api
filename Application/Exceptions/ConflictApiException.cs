using Microsoft.AspNetCore.Http;

namespace jobs_marketplace_api.Application.Exceptions;

public sealed class ConflictApiException : ApiException
{
    public ConflictApiException(string message)
        : base(StatusCodes.Status409Conflict, "conflict", message)
    {
    }
}
