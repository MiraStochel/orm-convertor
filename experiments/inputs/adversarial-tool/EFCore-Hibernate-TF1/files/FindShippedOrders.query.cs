public void FindShippedOrders()
{
    var q = ctx.Orders
        .Where(o => o.State == OrderState.Shipped)
        .Select(o => new { o.OrderId, o.Total })
        .ToList();
}
