public void Query()
{
    var q = ctx.ShopCustomers
        .Join(ctx.ShopOrders,
            c => c.CustomerId,
            o => o.CustomerId,
            (c, o) => new { c, o })
        .Where(x => x.o.OrderId < 3)
        .Select(x => x.c)
        .ToList();
}
