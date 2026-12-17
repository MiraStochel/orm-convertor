public void FindCustomerLabels()
{
    var q = ctx.Customers
        .Select(c => new { c.CustomerId, c.Label })
        .ToList();
}
