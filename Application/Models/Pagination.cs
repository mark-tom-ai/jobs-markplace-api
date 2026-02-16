namespace jobs_marketplace_api.Application.Models;

public static class Pagination
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 25;
    public const int MaxPageSize = 100;

    public static (int page, int pageSize) Normalize(int page, int pageSize)
    {
        var safePage = page < 1 ? DefaultPage : page;
        var safePageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);
        return (safePage, safePageSize);
    }
}
