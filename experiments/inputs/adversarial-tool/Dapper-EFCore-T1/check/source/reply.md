FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

```

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQuery
{
    public static List<dynamic> FindOrderCountsWithSubtotals(IDbConnection connection) =>
        connection.Query(@"SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM {{schema}}.ShopOrders AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
", new {  }).ToList();
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<dynamic> FindProductsMatching(IDbConnection connection, string pattern) =>
        connection.Query(@"SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE @pattern
", new { pattern }).ToList();
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    public static List<dynamic> FindUpperHalfByPrice(IDbConnection connection) =>
        connection.Query(@"SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC
", new {  }).ToList();
}
```

FILE: FindRunningQuantities.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
    public static List<dynamic> FindRunningQuantities(IDbConnection connection) =>
        connection.Query(@"SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
       SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                              ORDER BY ol.LineNumber
                              ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
FROM {{schema}}.ShopOrderLines AS ol
", new {  }).ToList();
}
```

FILE: FindPreviousOrderDates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    public static List<dynamic> FindPreviousOrderDates(IDbConnection connection) =>
        connection.Query(@"SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM {{schema}}.ShopOrders AS o
", new {  }).ToList();
}
```

FILE: FindPriceQuartiles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    public static List<dynamic> FindPriceQuartiles(IDbConnection connection) =>
        connection.Query(@"SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM {{schema}}.ShopProducts AS p
", new {  }).ToList();
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection) =>
        connection.Query(@"SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
FROM {{schema}}.ShopCustomers AS c
", new {  }).ToList();
}
```

FILE: FindLatestOrderPerCompany.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLatestOrderPerCompanyQuery
{
    public static List<dynamic> FindLatestOrderPerCompany(IDbConnection connection) =>
        connection.Query(@"SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
      FROM {{schema}}.ShopOrders AS o) AS src
PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv
", new {  }).ToList();
}
```

FILE: FindMonthEnds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindMonthEndsQuery
{
    public static List<dynamic> FindMonthEnds(IDbConnection connection) =>
        connection.Query(@"SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o
", new {  }).ToList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId) =>
        connection.Query<ShopOrder>(@"SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
WHERE o.CustomerId = @customerId
", new { customerId }).ToList();
}
```

