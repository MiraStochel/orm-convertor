FILE: Shop.cs | CSharpEntity
```csharp
#nullable enable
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

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: FindOrders.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersQuery
{
    public static IQueryable<ShopOrder> FindOrders(DbContext ctx, int? customerId, DateTime? since)
    {
        IQueryable<ShopOrder> q = ctx.Set<ShopOrder>();
        if (customerId != null)
            q = q.Where(o => o.CustomerId == customerId);
        if (since != null)
            q = q.Where(o => o.PlacedAt >= since);
        return q;
    }
}
```

FILE: CountOrdersOfCustomers.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class CountOrdersOfCustomersQuery
{
    public static IQueryable CountOrdersOfCustomers(DbContext ctx, List<int> customerIds)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => customerIds.Contains(o.CustomerId))
            .GroupBy(o => 1)
            .Select(g => (int?)g.Count())
            .DefaultIfEmpty()
            .Select(n => new { OrderCount = n ?? 0 });
    }
}
```

FILE: FindProducts.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsQuery
{
    public static IQueryable<ShopProduct> FindProducts(DbContext ctx, decimal? minPrice, bool? discontinued)
    {
        IQueryable<ShopProduct> q = ctx.Set<ShopProduct>();
        if (minPrice != null)
            q = q.Where(p => p.UnitPrice >= minPrice);
        else if (discontinued != null)
            q = q.Where(p => p.IsDiscontinued == discontinued);
        else
            q = q.Where(p => !p.IsDiscontinued);
        return q;
    }
}
```

FILE: FindProductsByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        IQueryable<ShopProduct> q = ctx.Set<ShopProduct>();
        if (ids != null && ids.Count > 0)
            q = q.Where(p => ids.Contains(p.ProductId));
        return q;
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        var pattern = "%" + text + "%";
        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static IQueryable<ShopCustomer> FindCustomersByName(DbContext ctx, string name)
    {
        IQueryable<ShopCustomer> q = ctx.Set<ShopCustomer>();
        if (!string.IsNullOrEmpty(name))
            q = q.Where(c => EF.Functions.Like(c.Name, name));
        return q;
    }
}
```

REPORT:
```json
{
  "assumptions": [
    "Each <if> and <choose> becomes a condition of the C# method on the same parameter; the <where> element only drops a leading AND, which conditional Where calls do not need.",
    "<if test=\"ids != null and !ids.isEmpty()\"> turns the filter off for an empty list, so an empty list returns every product.",
    "<bind> computes the pattern '%' + text + '%' without escaping; the text keeps its LIKE wildcards, so EF.Functions.Like is used rather than Contains.",
    "COUNT(*) without GROUP BY returns one row even when nothing matches; GroupBy(o => 1) with DefaultIfEmpty keeps that row as an IQueryable.",
    "OGNL name != '' is true for a text of spaces, so only null and the empty string turn the filter off."
  ]
}
```
