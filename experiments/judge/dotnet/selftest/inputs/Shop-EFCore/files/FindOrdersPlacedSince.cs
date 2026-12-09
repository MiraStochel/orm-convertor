using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static IQueryable<ShopOrder> FindOrdersPlacedSince(DbContext ctx, DateTime since, int[] customerIds)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.PlacedAt >= since && customerIds.Contains(o.CustomerId));
    }
}
