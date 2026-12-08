using Microsoft.EntityFrameworkCore;
using YorFit.Application.Utilities;

namespace YorFit.Infrastructure.Persistence.Repositories;

internal static class RepositoryPaginationExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int offset,
        int pageSize)
    {
        var totalCount = await query.CountAsync();
        var items = await query.Skip(offset).Take(pageSize).ToListAsync();
        return new PagedResult<T>(items, totalCount);
    }
}
