public void FindLineAmounts()
{
    var q = ctx.Orders
        .Select(o => new { o.OrderId, Amount = o.UnitPrice * o.Quantity })
        .ToList();
}
