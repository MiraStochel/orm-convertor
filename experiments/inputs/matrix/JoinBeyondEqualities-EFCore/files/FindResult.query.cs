public void Query()
{
    var q = ctx.ShopProducts
        .SelectMany(p => ctx.ShopOrderLines
                .Where(ol => ol.ProductId == p.ProductId && ol.UnitPrice < p.UnitPrice)
                .DefaultIfEmpty(),
            (p, ol) => new { p, ol })
        .Select(x => new { x.p.ProductName, x.ol.Description })
        .ToList();
}
