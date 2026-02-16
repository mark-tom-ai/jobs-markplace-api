using FluentAssertions;
using jobs_marketplace_api.Infrastructure.Persistence.InMemory;

namespace jobs_marketplace_api.Tests;

public sealed class TextSearchIndexTests
{
    [Fact]
    public void SearchCandidates_Should_ReturnCandidateForPartialTerm()
    {
        var index = new TextSearchIndex();
        index.Upsert(1, "Smith");
        index.Upsert(2, "Johnson");

        var candidates = index.SearchCandidates("mit");

        candidates.Should().Contain(1);
        candidates.Should().NotContain(2);
        index.Contains(1, "smi").Should().BeTrue();
    }
}
