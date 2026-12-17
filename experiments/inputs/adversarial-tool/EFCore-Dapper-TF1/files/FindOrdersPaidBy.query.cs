public void FindOrdersPaidBy()
{
    var q = ctx.Orders
        .Where(o => o.Payer.Name == name)
        .Select(o => new { o.OrderId, o.Total })
        .ToList();
}
