public List<ShopProduct> FindDiscontinuedProducts()
{
    return ctx.ShopProducts
        .Where(p => p.IsDiscontinued)
        .ToList();
}
