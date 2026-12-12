// The joined order is absent for a customer without one, so its moment is read as a
// nullable one and the constant stands in for it, as COALESCE does in the SQL-shaped rows.
public void Query()
{
    var q = ctx.ShopCustomers
        .LeftJoin(ctx.ShopOrders.Where(o => o.PlacedAt > new DateTime(2025, 1, 1)),
            c => c.CustomerId,
            o => o.CustomerId,
            (c, o) => new { c, o })
        .Select(x => new { x.c.Name, LastOrderAt = (DateTime?)x.o.PlacedAt ?? new DateTime(2024, 12, 24, 18, 30, 0) })
        .ToList();
}
