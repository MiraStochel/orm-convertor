public void FindNicknames()
{
    var q = ctx.Customers
        .Select(c => new { c.CustomerId, Nickname = c.Profile!.Nickname })
        .ToList();
}
