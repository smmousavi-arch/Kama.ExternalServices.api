using Kama.Domain;
using Microsoft.EntityFrameworkCore;

namespace Kama.Infrastructure;

public static class PaginationExtensions
{
    public static async Task<Pagination<TEntity>> ToPaginationAsync<TEntity>(
        this IQueryable<TEntity> query,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken) where TEntity : Entity
    {
        int totalCount = await query.CountAsync(cancellationToken);

        if (pageIndex != 0)
        {
            query = query.Skip(pageSize * (pageIndex - 1)).Take(pageSize);
        }

        List<TEntity> result = await query.ToListAsync(cancellationToken);
        return new Pagination<TEntity>(result, totalCount);
    }
}
