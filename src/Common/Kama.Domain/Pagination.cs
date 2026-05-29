namespace Kama.Domain;

public sealed class Pagination<TEntity>(List<TEntity> items, int totalCount) where TEntity : Entity
{
    public List<TEntity> Items => items;

    public int TotalCount => totalCount;
}
