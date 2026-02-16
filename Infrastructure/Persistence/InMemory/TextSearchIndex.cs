using System.Collections.Concurrent;

namespace jobs_marketplace_api.Infrastructure.Persistence.InMemory;

public sealed class TextSearchIndex
{
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<int, byte>> _trigramToIds = new();
    private readonly ConcurrentDictionary<int, string> _normalizedValueById = new();

    public void Upsert(int id, string value)
    {
        var normalized = Normalize(value);
        _normalizedValueById[id] = normalized;
        foreach (var trigram in BuildTrigrams(normalized))
        {
            var ids = _trigramToIds.GetOrAdd(trigram, _ => new ConcurrentDictionary<int, byte>());
            ids.TryAdd(id, 0);
        }
    }

    public IReadOnlyCollection<int> SearchCandidates(string term)
    {
        var normalized = Normalize(term);
        var trigrams = BuildTrigrams(normalized).ToArray();

        if (trigrams.Length == 0)
        {
            return _normalizedValueById.Keys.ToArray();
        }

        HashSet<int>? result = null;
        foreach (var trigram in trigrams)
        {
            if (!_trigramToIds.TryGetValue(trigram, out var ids))
            {
                return Array.Empty<int>();
            }

            if (result is null)
            {
                result = ids.Keys.ToHashSet();
                continue;
            }

            result.IntersectWith(ids.Keys);
            if (result.Count == 0)
            {
                return Array.Empty<int>();
            }
        }

        return result is null ? Array.Empty<int>() : result;
    }

    public bool Contains(int id, string term)
    {
        if (!_normalizedValueById.TryGetValue(id, out var value))
        {
            return false;
        }

        return value.Contains(Normalize(term), StringComparison.Ordinal);
    }

    private static IEnumerable<string> BuildTrigrams(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            yield break;
        }

        if (input.Length < 3)
        {
            yield return input;
            yield break;
        }

        for (var i = 0; i <= input.Length - 3; i++)
        {
            yield return input.Substring(i, 3);
        }
    }

    public static string Normalize(string input) => input.Trim().ToLowerInvariant();
}
