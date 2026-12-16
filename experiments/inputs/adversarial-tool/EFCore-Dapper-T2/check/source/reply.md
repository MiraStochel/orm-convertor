FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
}


```

FILE: FindAfternoonOrders.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAfternoonOrdersQuery
{
    public static object FindAfternoonOrders(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.PlacedAt.TimeOfDay > new TimeSpan(12, 0, 0));
    }
}
```

FILE: FindAllocationCounts.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static object FindAllocationCounts(DbContext ctx)
    {
        return (from o in ctx.Set<ShopOrder>()
                 let allocations = ctx.Set<ShopOrderLineAllocation>()
                     .Count(a => a.CompanyId == o.CompanyId && a.OrderId == o.OrderId)
                 select new { o.CompanyId, o.OrderId, Allocations = allocations });
    }
}
```

FILE: FindDepartmentsNearTop.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static object FindDepartmentsNearTop(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Where(d => d.ParentDepartmentId.GetValueOrDefault() <= 1);
    }
}
```

FILE: FindLargeLineCounts.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLargeLineCountsQuery
{
    public static object FindLargeLineCounts(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new { ProductId = g.Key, LargeLines = g.Count(ol => ol.Quantity > 5) });
    }
}
```

FILE: FindLastCancelledOrder.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLastCancelledOrderQuery
{
    public static object FindLastCancelledOrder(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .OrderBy(o => o.IsCancelled)
            .ThenBy(o => o.PlacedAt)
            .LastOrDefault();
    }
}
```

FILE: FindNameMarkers.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static object FindNameMarkers(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Select(p => new { p.ProductId, FirstE = p.ProductName.IndexOf("e") });
    }
}
```

FILE: FindOrderAllocations.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderAllocationsQuery
{
    public static object FindOrderAllocations(DbContext ctx)
    {
        return (from o in ctx.Set<ShopOrder>()
                 join a in ctx.Set<ShopOrderLineAllocation>()
                     on new { o.CompanyId, o.OrderId } equals new { a.CompanyId, a.OrderId } into allocations
                 from a in allocations.DefaultIfEmpty()
                 select new { o.CompanyId, o.OrderId, AllocationId = (int?)a.AllocationId, AllocatedQuantity = (int?)a.AllocatedQuantity });
    }
}
```

FILE: FindProductsBySku.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsBySkuQuery
{
    public static object FindProductsBySku(DbContext ctx, string sku)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => p.Sku == sku);
    }
}
```

FILE: FindTwoMostExpensive.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindTwoMostExpensiveQuery
{
    public static object FindTwoMostExpensive(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .OrderBy(p => p.UnitPrice)
            .Reverse()
            .Take(2);
    }
}
```

FILE: HasCancelledOrders.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class HasCancelledOrdersQuery
{
    public static object HasCancelledOrders(DbContext ctx, int customerId)
    {
        return ctx.Set<ShopOrder>().Any(o => o.CustomerId == customerId && o.IsCancelled);
    }
}
```

