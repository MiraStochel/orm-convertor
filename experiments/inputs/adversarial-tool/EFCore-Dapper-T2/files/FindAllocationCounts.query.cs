public void FindAllocationCounts()
{
    var q = (from o in ctx.ShopOrders
             let allocations = ctx.ShopOrderLineAllocations
                 .Count(a => a.CompanyId == o.CompanyId && a.OrderId == o.OrderId)
             select new { o.CompanyId, o.OrderId, Allocations = allocations })
            .ToList();
}
