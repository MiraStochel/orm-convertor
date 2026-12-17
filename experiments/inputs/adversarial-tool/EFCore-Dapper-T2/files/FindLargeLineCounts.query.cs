public void FindLargeLineCounts()
{
    var q = ctx.ShopOrderLines
        .GroupBy(ol => ol.ProductId)
        .Select(g => new { ProductId = g.Key, LargeLines = g.Count(ol => ol.Quantity > 5) })
        .ToList();
}
