public void Query(int? minQuantity, int? productId)
{
    IQueryable<ShopOrderLine> q = ctx.ShopOrderLines;
    if (minQuantity != null)
        q = q.Where(ol => ol.Quantity >= minQuantity);
    if (productId != null)
        q = q.Where(ol => ol.ProductId == productId);
    var lines = q.ToList();
}
