public void FindCustomersInCity()
{
    var q = ctx.Customers
        .Where(c => c.City == city)
        .Select(c => new { c.CustomerId, c.Name })
        .ToList();
}
