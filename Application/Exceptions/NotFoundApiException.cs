using Microsoft.AspNetCore.Http;

namespace jobs_marketplace_api.Application.Exceptions;

public sealed class NotFoundApiException : ApiException
{
    public NotFoundApiException(string message)
        : base(StatusCodes.Status404NotFound, "not_found", message)
    {
    }
}
