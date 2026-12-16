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

```

FILE: FindAllocationLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationLabelsQuery
{
    public static object FindAllocationLabels(DbContext ctx)
    {
        return ctx.Set<ShopOrderLineAllocation>()
            .Select(a => new { a.CompanyId, a.OrderId, a.LineNumber, a.AllocationId, Label = "[" + a.Notes + "]" })
            .ToList();
    }
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static object FindAllocationNotes(DbContext ctx)
    {
        return ctx.Set<ShopOrderLineAllocation>()
            .GroupBy(a => new { a.CompanyId, a.OrderId })
            .Select(g => new
            {
                g.Key.CompanyId,
                g.Key.OrderId,
                Notes = string.Join("; ", g.OrderBy(a => a.LineNumber).ThenBy(a => a.AllocationId).Select(a => a.Notes))
            })
            .ToList();
    }
}
```

FILE: FindCheapestAfterFirst.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCheapestAfterFirstQuery
{
    public static object FindCheapestAfterFirst(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .OrderBy(p => p.UnitPrice).ThenBy(p => p.ProductId)
            .Take(4)
            .Skip(1)
            .Select(p => new { p.ProductId, p.ProductName })
            .ToList();
    }
}
```

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static object FindMostExpensiveLinePerProduct(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => g.OrderByDescending(ol => ol.UnitPrice).ThenBy(ol => ol.CompanyId).ThenBy(ol => ol.OrderId).First())
            .ToList();
    }
}
```

FILE: FindOrderCountWithLargeLines.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountWithLargeLinesQuery
{
    public static object FindOrderCountWithLargeLines(DbContext ctx)
    {
        return (from o in ctx.Set<ShopOrder>()
                     join l in ctx.Set<ShopOrderLine>() on new { o.CompanyId, o.OrderId } equals new { l.CompanyId, l.OrderId }
                     where l.Quantity > 5
                     select o)
            .Distinct()
            .Count();
    }
}
```

FILE: FindOrders.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersQuery
{
    public static List<ShopOrder> FindOrders(DbContext ctx, int? customerId, bool openOnly)
    {
        IQueryable<ShopOrder> q = ctx.Set<ShopOrder>();
        if (customerId != null)
            q = q.Where(o => o.CustomerId == customerId);
        if (openOnly)
            q = q.Where(o => !o.IsCancelled);
        return q.ToList();
    }
}
```

FILE: FindOrdersWithOnlyPartialAllocations.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersWithOnlyPartialAllocationsQuery
{
    public static object FindOrdersWithOnlyPartialAllocations(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => ctx.Set<ShopOrderLineAllocation>()
                .Where(a => a.CompanyId == o.CompanyId && a.OrderId == o.OrderId)
                .All(a => a.Notes == "partial"))
            .Select(o => new { o.CompanyId, o.OrderId })
            .ToList();
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();
        var pattern = "%" + text.Trim() + "%";
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern))
            .ToList();
    }
}
```

FILE: FindTotalOfCheapestThree.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindTotalOfCheapestThreeQuery
{
    public static object FindTotalOfCheapestThree(DbContext ctx, decimal minPrice)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice >= minPrice)
            .OrderBy(p => p.UnitPrice).ThenBy(p => p.ProductId)
            .Take(3)
            .Sum(p => p.UnitPrice);
    }
}
```

