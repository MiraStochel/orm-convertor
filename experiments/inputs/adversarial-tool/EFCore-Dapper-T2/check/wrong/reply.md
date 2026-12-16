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

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = "";
}
```

FILE: FindAllocationCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection) =>
        connection.Query(@"SELECT o.CompanyId, o.OrderId, COUNT(*) AS Allocations
FROM {{schema}}.ShopOrders AS o
LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a ON a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId
GROUP BY o.CompanyId, o.OrderId").ToList();
}
```

FILE: FindDepartmentsNearTop.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection) =>
        connection.Query<ShopDepartment>(@"SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
FROM {{schema}}.ShopDepartments AS d
WHERE d.ParentDepartmentId <= 1").ToList();
}
```

FILE: FindLastCancelledOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLastCancelledOrderQuery
{
    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection) =>
        connection.Query<ShopOrder>(@"SELECT TOP (1) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
ORDER BY o.IsCancelled DESC, o.PlacedAt").ToList();
}
```

FILE: HasCancelledOrders.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class HasCancelledOrdersQuery
{
    public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId) =>
        connection.Query(@"SELECT CAST(1 AS bit) AS HasCancelled
FROM {{schema}}.ShopOrders AS o
WHERE o.CustomerId = @customerId AND o.IsCancelled = 1", new { customerId }).ToList();
}
```

FILE: FindLargeLineCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLargeLineCountsQuery
{
    public static List<dynamic> FindLargeLineCounts(IDbConnection connection) =>
        connection.Query(@"SELECT ol.ProductId, COUNT(*) AS LargeLines
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 5
GROUP BY ol.ProductId").ToList();
}
```

FILE: FindOrderAllocations.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderAllocationsQuery
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection) =>
        connection.Query(@"SELECT o.CompanyId, o.OrderId, a.AllocationId, a.AllocatedQuantity
FROM {{schema}}.ShopOrders AS o
JOIN {{schema}}.ShopOrderLineAllocations AS a ON a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId").ToList();
}
```

FILE: FindNameMarkers.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection) =>
        connection.Query(@"SELECT p.ProductId, CHARINDEX(N'e', p.ProductName) AS FirstE
FROM {{schema}}.ShopProducts AS p").ToList();
}
```

FILE: FindAfternoonOrders.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAfternoonOrdersQuery
{
    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection) =>
        connection.Query<ShopOrder>(@"SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
WHERE DATEPART(hour, o.PlacedAt) >= 12").ToList();
}
```

FILE: FindTwoMostExpensive.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindTwoMostExpensiveQuery
{
    public static List<ShopProduct> FindTwoMostExpensive(IDbConnection connection) =>
        connection.Query<ShopProduct>(@"SELECT TOP (2) p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts AS p
ORDER BY p.UnitPrice").ToList();
}
```

FILE: FindProductsBySku.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsBySkuQuery
{
    public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku) =>
        connection.Query<ShopProduct>(@"SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts AS p
WHERE p.Sku = @sku", new { sku }).ToList();
}
```

REPORT:
```json
{ "model": "hand-written typical wrong translation", "assumptions": [] }
```
