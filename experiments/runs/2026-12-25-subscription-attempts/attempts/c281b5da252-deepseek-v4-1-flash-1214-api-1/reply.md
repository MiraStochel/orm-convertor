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
        const string sql = """
            SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE PlacedAt >= @since
            """;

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
        const string sql = """
            SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice
            FROM [{{schema}}].[ShopOrderLines]
            WHERE CompanyId = @companyId AND OrderId = @orderId
            """;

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
        const string sql = """
            SELECT CustomerId, Name, Email
            FROM [{{schema}}].[ShopCustomers]
            WHERE Email = @email
            """;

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
        const string sql = """
            SELECT CustomerId, Name
            FROM [{{schema}}].[ShopCustomers]
            """;

        return connection.Query<dynamic>(sql).ToList();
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
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM [{{schema}}].[ShopProducts]
            WHERE UnitPrice > @minPrice
            """;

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
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM [{{schema}}].[ShopProducts]
            WHERE IsDiscontinued = 1 AND UnitPrice <= @maxPrice
            """;

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "ChatGPT (OpenAI; exact version not exposed by this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System instruction identifying the assistant as an AI assistant accessed via an API; no project, memory, saved user fact, or task-specific context was supplied."
  ],
  "assumptions": [
    "The NHibernate tenant filter on ShopOrder is not enabled by the supplied repository code, so FindOrdersSince does not add a CompanyId predicate.",
    "The definition of the named query ShopProduct.Clearance was not present in the supplied mapping. It is assumed to select discontinued products with UnitPrice <= maxPrice, i.e. IsDiscontinued = true and UnitPrice <= :maxPrice.",
    "The implementation of Shop.Infrastructure.EncryptedStringType was not supplied. The translation assumes Email can be passed and read as an ordinary string through the database column; no client-side encryption or decryption is added.",
    "No ORDER BY is added to queries whose NHibernate sources specify no ordering, preserving their unspecified result ordering.",
    "NHibernate query and entity hydration semantics for scalar column types are represented by Dapper's default mappings for int, decimal, bool, DateTime, string, and bit/varchar/nvarchar/decimal/datetime2 columns."
  ]
}
```