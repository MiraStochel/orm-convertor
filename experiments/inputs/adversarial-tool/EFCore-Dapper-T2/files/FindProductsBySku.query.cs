public void FindProductsBySku()
{
    var q = ctx.ShopProducts
        .Where(p => p.Sku == sku)
        .ToList();
}
