public void FindNameMarkers()
{
    var q = ctx.ShopProducts
        .Select(p => new { p.ProductId, FirstE = p.ProductName.IndexOf("e") })
        .ToList();
}
