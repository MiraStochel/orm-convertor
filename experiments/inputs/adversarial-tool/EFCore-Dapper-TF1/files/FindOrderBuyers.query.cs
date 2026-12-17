public void FindOrderBuyers()
{
    var q = ctx.Orders
        .Select(o => new { o.OrderId, BuyerName = o.Buyer!.Name })
        .ToList();
}
