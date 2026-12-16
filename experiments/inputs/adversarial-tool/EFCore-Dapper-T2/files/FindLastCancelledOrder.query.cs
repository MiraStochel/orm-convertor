public void Query()
{
    var order = ctx.ShopOrders
        .OrderBy(o => o.IsCancelled)
        .ThenBy(o => o.PlacedAt)
        .LastOrDefault();
}
