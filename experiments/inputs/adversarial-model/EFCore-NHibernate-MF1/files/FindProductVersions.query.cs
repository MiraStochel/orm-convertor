public void FindProductVersions()
{
    var q = ctx.Products
        .Select(p => new { p.ProductId, p.Version })
        .ToList();
}
