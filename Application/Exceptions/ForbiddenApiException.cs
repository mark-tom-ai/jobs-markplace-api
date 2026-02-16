using Microsoft.AspNetCore.Http;

namespace jobs_marketplace_api.Application.Exceptions;

public sealed class ForbiddenApiException : ApiException
{
    public ForbiddenApiException(string message)
        : base(StatusCodes.Status403Forbidden, "forbidden", message)
    {
    }
}
