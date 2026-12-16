public List<ShopOrder> FindFirstOpenOrders(IQueryable<ShopOrder> orders, int count)
{
    return orders
        .Where(o => !o.IsCancelled)
        .OrderBy(o => o.PlacedAt)
        .Take(count)
        .ToList();
}
