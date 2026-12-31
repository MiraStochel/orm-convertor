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
        => obj is ShopOrderLine other
           && other.CompanyId == CompanyId
           && other.OrderId == OrderId
           && other.LineNumber == LineNumber;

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
            SELECT
                [CompanyId],
                [OrderId],
                [CustomerId],
                [PlacedAt],
                [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [PlacedAt] >= @since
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
    public static List<ShopOrderLine> FindOrderLines(
        IDbConnection connection,
        int companyId,
        int orderId)
    {
        const string sql = """
            SELECT
                [CompanyId],
                [OrderId],
                [LineNumber],
                [ProductId],
                [Quantity],
                [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [CompanyId] = @companyId
              AND [OrderId] = @orderId
            """;

        return connection.Query<ShopOrderLine>(
            sql,
            new { companyId, orderId }).ToList();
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
    public static List<ShopCustomer> FindCustomerByEmail(
        IDbConnection connection,
        string email)
    {
        const string sql = """
            SELECT
                [CustomerId],
                [Name],
                [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] = @email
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
            SELECT
                [CustomerId] AS [CustomerId],
                [Name] AS [Name]
            FROM [{{schema}}].[ShopCustomers]
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<ShopProduct> FindProductsAbovePrice(
        IDbConnection connection,
        decimal minPrice)
    {
        const string sql = """
            SELECT
                [ProductId],
                [ProductName],
                [Sku],
                [UnitPrice],
                [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [UnitPrice] > @minPrice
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
    public static List<ShopProduct> FindClearanceProducts(
        IDbConnection connection,
        decimal maxPrice)
    {
        const string sql = """
            SELECT
                [ProductId],
                [ProductName],
                [Sku],
                [UnitPrice],
                [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 1
              AND [UnitPrice] <= @maxPrice
            """;

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal placeholder {{schema}} is written into every SQL table reference and is replaced by the caller with the actual schema name.",
    "The NHibernate tenant filter is not enabled by the supplied code and no tenant/companyId parameter is supplied to FindOrdersSince, so no CompanyId predicate is added.",
    "The named query ShopProduct.Clearance is not defined in the supplied mapping. It is assumed to select products where IsDiscontinued is true and UnitPrice is less than or equal to maxPrice, returning all ShopProduct columns.",
    "No algorithm or key is supplied for Shop.Infrastructure.EncryptedStringType. It is therefore assumed to be transparent for this translation, with plaintext values stored in and compared against Email; no application-side decryption is performed.",
    "No ORDER BY clauses are added because the source HQL queries do not specify any ordering.",
    "The HQL object[] projection from FindCustomerNames is translated to Dapper dynamic rows with columns named CustomerId and Name, as required by the caller contract."
  ]
}
```