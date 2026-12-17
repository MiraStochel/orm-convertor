public void FindAfternoonOrders()
{
    var q = ctx.ShopOrders
        .Where(o => o.PlacedAt.TimeOfDay > new TimeSpan(12, 0, 0))
        .ToList();
}
