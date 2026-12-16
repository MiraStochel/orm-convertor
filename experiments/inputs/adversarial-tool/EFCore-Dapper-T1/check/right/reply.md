FILE: Shop.cs | CSharpEntity
```csharp
#nullable enable
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static List<dynamic> FindAllocationNotes(IDbConnection connection) =>
        connection.Query(@"
SELECT a.CompanyId, a.OrderId,
       COALESCE(STRING_AGG(CAST(COALESCE(a.Notes, N'') AS nvarchar(max)), N'; ')
                WITHIN GROUP (ORDER BY a.LineNumber, a.AllocationId), N'') AS Notes
FROM {{schema}}.ShopOrderLineAllocations AS a
GROUP BY a.CompanyId, a.OrderId").ToList();
}
```

FILE: FindCheapestAfterFirst.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCheapestAfterFirstQuery
{
    public static List<dynamic> FindCheapestAfterFirst(IDbConnection connection) =>
        connection.Query(@"
SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
ORDER BY p.UnitPrice, p.ProductId
OFFSET 1 ROWS FETCH NEXT 3 ROWS ONLY").ToList();
}
```

FILE: FindAllocationLabels.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllocationLabelsQuery
{
    public static List<dynamic> FindAllocationLabels(IDbConnection connection) =>
        connection.Query(@"
SELECT a.CompanyId, a.OrderId, a.LineNumber, a.AllocationId,
       N'[' + COALESCE(a.Notes, N'') + N']' AS Label
FROM {{schema}}.ShopOrderLineAllocations AS a").ToList();
}
```

FILE: FindTotalOfCheapestThree.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindTotalOfCheapestThreeQuery
{
    public static List<dynamic> FindTotalOfCheapestThree(IDbConnection connection, decimal minPrice) =>
        connection.Query(@"
SELECT COALESCE(SUM(t.UnitPrice), 0) AS Total
FROM (SELECT TOP (3) p.UnitPrice
      FROM {{schema}}.ShopProducts AS p
      WHERE p.UnitPrice >= @minPrice
      ORDER BY p.UnitPrice, p.ProductId) AS t", new { minPrice }).ToList();
}
```

FILE: FindOrders.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersQuery
{
    public static List<ShopOrder> FindOrders(IDbConnection connection, int? customerId, bool openOnly) =>
        connection.Query<ShopOrder>(@"
SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
WHERE (@customerId IS NULL OR o.CustomerId = @customerId)
  AND (@openOnly = 0 OR o.IsCancelled = 0)", new { customerId, openOnly }).ToList();
}
```

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection) =>
        connection.Query<ShopOrderLine>(@"
SELECT r.CompanyId, r.OrderId, r.LineNumber, r.ProductId, r.Description, r.Quantity, r.UnitPrice
FROM (SELECT ol.*, ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                                      ORDER BY ol.UnitPrice DESC, ol.CompanyId, ol.OrderId) AS rn
      FROM {{schema}}.ShopOrderLines AS ol) AS r
WHERE r.rn = 1").ToList();
}
```

FILE: FindOrdersWithOnlyPartialAllocations.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersWithOnlyPartialAllocationsQuery
{
    public static List<dynamic> FindOrdersWithOnlyPartialAllocations(IDbConnection connection) =>
        connection.Query(@"
SELECT o.CompanyId, o.OrderId
FROM {{schema}}.ShopOrders AS o
WHERE NOT EXISTS (SELECT 1 FROM {{schema}}.ShopOrderLineAllocations AS a
                  WHERE a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId
                    AND (a.Notes <> N'partial' OR a.Notes IS NULL))").ToList();
}
```

FILE: FindOrderCountWithLargeLines.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderCountWithLargeLinesQuery
{
    public static List<dynamic> FindOrderCountWithLargeLines(IDbConnection connection) =>
        connection.Query(@"
SELECT COUNT(*) AS Orders
FROM (SELECT DISTINCT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
      FROM {{schema}}.ShopOrders AS o
      JOIN {{schema}}.ShopOrderLines AS l ON l.CompanyId = o.CompanyId AND l.OrderId = o.OrderId
      WHERE l.Quantity > 5) AS d").ToList();
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();
        var pattern = "%" + text.Trim() + "%";
        return connection.Query<ShopProduct>(@"
SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName LIKE @pattern", new { pattern }).ToList();
    }
}
```


REPORT:
```json
{
  "assumptions": [
    "string.Join and the C# concatenation take NULL as the empty string, as EF Core translates them; STRING_AGG keeps the source order with WITHIN GROUP.",
    "Take(4).Skip(1) returns the second to the fourth row; Take(3).Sum() sums at most three rows and returns 0 for none.",
    "The conditional composition of FindOrders tests only parameters, so one text with @p IS NULL OR … returns the rows of every branch.",
    "GroupBy(…).Select(g => g.OrderBy…First()) returns the first row of every group in the stated order.",
    "All(a => a.Notes == \"partial\") is false for a NULL note under EF Core's null semantics.",
    "Distinct().Count() counts distinct orders, i.e. distinct keys.",
    "The guard and Trim() of FindProductsMatching run in the method before the query."
  ]
}
```
