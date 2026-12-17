public void FindOrdersShippedTo()
{
    var q = ctx.Orders
        .Where(o => o.ShipTo.City == city)
        .Select(o => new { o.OrderId, o.ShipTo.Street })
        .ToList();
}
