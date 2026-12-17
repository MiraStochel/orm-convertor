public List<ShopProduct> FindProductsMatching(string text)
{
    if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
        return new List<ShopProduct>();
    var pattern = "%" + text.Trim() + "%";
    return ctx.ShopProducts
        .Where(p => EF.Functions.Like(p.ProductName, pattern))
        .ToList();
}
