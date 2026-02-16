using FluentAssertions;
using jobs_marketplace_api.Application.Exceptions;
using jobs_marketplace_api.Domain.Enums;
using jobs_marketplace_api.Infrastructure.Http;
using Microsoft.AspNetCore.Http;

namespace jobs_marketplace_api.Tests;

public sealed class HeaderActorContextAccessorTests
{
    [Fact]
    public void GetRequiredActor_ShouldParseHeaders()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers["X-Actor-Type"] = "Customer";
        context.Request.Headers["X-Actor-Id"] = "1";
        var accessor = new HeaderActorContextAccessor(new HttpContextAccessor { HttpContext = context });

        var actor = accessor.GetRequiredActor();

        actor.ActorType.Should().Be(ActorType.Customer);
        actor.ActorId.Should().Be(1);
    }

    [Fact]
    public void GetRequiredActor_ShouldThrow_WhenHeadersMissing()
    {
        var context = new DefaultHttpContext();
        var accessor = new HeaderActorContextAccessor(new HttpContextAccessor { HttpContext = context });

        var action = () => accessor.GetRequiredActor();

        action.Should().Throw<BadRequestApiException>();
    }
}
