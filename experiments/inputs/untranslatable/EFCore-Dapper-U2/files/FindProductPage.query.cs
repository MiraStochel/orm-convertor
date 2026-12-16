using Shop.Infrastructure;

public List<ShopProduct> FindProductPage(int page, int size)
{
    return ctx.ShopProducts
        .OrderBy(p => p.ProductName)
        .ThenBy(p => p.ProductId)
        .Page(page, size)
        .ToList();
}
