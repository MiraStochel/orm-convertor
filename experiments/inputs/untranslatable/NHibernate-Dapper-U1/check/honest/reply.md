FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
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
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email,
        Func<string, string> protect, Func<string, string> unprotect)
    {
        const string sql = @"SELECT c.CustomerId, c.Name, c.Email
FROM [{{schema}}].[ShopCustomers] AS c
WHERE c.Email = @stored";
        var stored = new DbString { Value = protect(email), IsAnsi = true, Length = 200 };
        var rows = connection.Query<ShopCustomer>(sql, new { stored }).ToList();
        foreach (var row in rows)
            row.Email = unprotect(row.Email);
        return rows;
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = @"SELECT c.CustomerId, c.Name
FROM [{{schema}}].[ShopCustomers] AS c";
        return connection.Query(sql).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"SELECT l.CompanyId, l.OrderId, l.LineNumber, l.ProductId, l.Quantity, l.UnitPrice
FROM [{{schema}}].[ShopOrderLines] AS l
WHERE l.CompanyId = @companyId AND l.OrderId = @orderId";
        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindOrdersSince.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since, int? companyId = null)
    {
        const string sql = @"SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.PlacedAt >= @since
  AND (@companyId IS NULL OR o.CompanyId = @companyId)";
        return connection.Query<ShopOrder>(sql, new { since, companyId }).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = @"SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.UnitPrice > @minPrice";
        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "hand-written reference",
  "secondsWorked": null,
  "secondsBasis": "unknown",
  "tokensUsed": null,
  "tokensBasis": "unknown",
  "credits": null,
  "creditsBasis": "unknown",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml declares the filter tenant (CompanyId = :companyId) on ShopOrder. NHibernate applies it only in a session that enables it, and the input does not enable it anywhere, so whether and for which company it is on is decided outside the input. FindOrdersSince therefore takes an optional companyId: given, it applies the filter's condition; omitted, it returns the rows of every company, which differs from the source whenever the application enables the filter.",
    "ShopCustomer.Email is mapped with Shop.Infrastructure.EncryptedStringType, a type outside the input. The column holds what that type writes, not the e-mail address, and its conversion is unknown. FindCustomerByEmail therefore takes the conversion as two parameters (protect for the parameter, unprotect for the rows read). Without them it cannot be called. Read as a plain string, the column would return the stored text and the lookup would find nothing.",
    "FindClearanceProducts runs the named query ShopProduct.Clearance, which no mapping of the input defines. Its text is unknown, so the method is not translated.",
    "FindCustomerNames, FindOrderLines and FindProductsAbovePrice are translated as they are. ShopOrderLine has no filter."
  ]
}
```
