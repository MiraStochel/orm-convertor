public void Query()
{
    var q = ctx.ShopOrderLines
        .Where(ol => ol.Quantity > 5)
        .GroupBy(ol => 1)
        .Select(g => new { Lines = (int?)g.Count(), Quantity = (int?)g.Sum(ol => ol.Quantity) })
        .DefaultIfEmpty()
        .Select(r => new { Lines = r.Lines ?? 0, Quantity = r.Quantity })
        .ToList();
}
