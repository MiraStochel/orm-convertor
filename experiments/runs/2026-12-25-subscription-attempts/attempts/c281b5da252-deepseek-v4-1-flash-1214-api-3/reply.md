FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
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

    public override bool Equals(object? obj)
        => obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrderLine other && other.CompanyId == CompanyId && other.OrderId == OrderId && other.LineNumber == LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: FindOrdersSince.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = "SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled FROM [{{schema}}].[ShopOrders] AS o WHERE o.PlacedAt >= @since";
        return connection.Query<ShopOrder>(sql, new { since }).ToList();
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
        const string sql = "SELECT l.CompanyId, l.OrderId, l.LineNumber, l.ProductId, l.Quantity, l.UnitPrice FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.CompanyId = @companyId AND l.OrderId = @orderId";
        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = "SELECT c.CustomerId, c.Name, c.Email FROM [{{schema}}].[ShopCustomers] AS c WHERE c.Email = @email";
        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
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
        const string sql = "SELECT c.CustomerId AS CustomerId, c.Name AS Name FROM [{{schema}}].[ShopCustomers] AS c";
        return connection.Query(sql).ToList();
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
        const string sql = "SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued FROM [{{schema}}].[ShopProducts] AS p WHERE p.UnitPrice > @minPrice";
        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = "SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued FROM [{{schema}}].[ShopProducts] AS p WHERE p.IsDiscontinued = 1 AND p.UnitPrice <= @maxPrice";
        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping does not define the named query ShopProduct.Clearance. It is assumed to select discontinued products whose UnitPrice is less than or equal to maxPrice.",
    "The implementation of Shop.Infrastructure.EncryptedStringType was not supplied. Direct SQL comparison and string materialization are assumed to reproduce its database behavior; a non-identity application-level encryption implementation could not be replicated under the stated compilation and package constraints.",
    "The NHibernate tenant filter on ShopOrder is not enabled by the supplied repository code, so FindOrdersSince does not add a CompanyId predicate.",
    "No ORDER BY was added because the source HQL queries do not specify one.",
    "The placeholder {{schema}} is used inside SQL Server identifier brackets for every referenced table."
  ]
}
```