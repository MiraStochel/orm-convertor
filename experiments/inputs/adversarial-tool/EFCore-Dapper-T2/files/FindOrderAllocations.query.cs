public void FindOrderAllocations()
{
    var q = (from o in ctx.ShopOrders
             join a in ctx.ShopOrderLineAllocations
                 on new { o.CompanyId, o.OrderId } equals new { a.CompanyId, a.OrderId } into allocations
             from a in allocations.DefaultIfEmpty()
             select new { o.CompanyId, o.OrderId, AllocationId = (int?)a.AllocationId, AllocatedQuantity = (int?)a.AllocatedQuantity })
            .ToList();
}
