public void HasCancelledOrders()
{
    var hasCancelled = ctx.ShopOrders.Any(o => o.CustomerId == customerId && o.IsCancelled);
}
