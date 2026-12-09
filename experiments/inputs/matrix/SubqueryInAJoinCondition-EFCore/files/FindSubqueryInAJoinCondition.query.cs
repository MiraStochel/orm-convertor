public void Query()
{
    var q = ctx.ShopProducts
        .SelectMany(p => ctx.ShopOrderLines
                .Where(ol => ol.ProductId == p.ProductId && ctx.ShopOrderLines.Where(l => l.Quantity > 5).Select(l => l.ProductId).Contains(p.ProductId))
                .DefaultIfEmpty(),
            (p, ol) => new { p, ol })
        .Select(x => new { x.p.ProductName, x.ol.Description })
        .ToList();
}
