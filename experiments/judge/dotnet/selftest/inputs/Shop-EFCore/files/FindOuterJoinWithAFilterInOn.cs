using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOuterJoinWithAFilterInOnQuery
{
    public static IQueryable FindOuterJoinWithAFilterInOn(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .LeftJoin(ctx.Set<ShopOrderLine>().Where(ol => ol.Quantity > 5),
                p => p.ProductId,
                ol => ol.ProductId,
                (p, ol) => new { p.ProductName, ol.Description });
    }
}
