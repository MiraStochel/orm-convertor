FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // Value as stored: the source reads it through EncryptedStringType, which is not part of the input.
    public string Email { get; set; } = null!;
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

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
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[PlacedAt] >= @since
            """;

        // Sent as datetime2, as NHibernate does; without the explicit type it would go out as datetime, rounded to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).AsList();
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
            SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS l
            WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId
            """;

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).AsList();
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
        // Compares the stored value as it is: EncryptedStringType is not part of the input, so email is not encrypted here.
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[Email]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Email] = @email
            """;

        return connection.Query<ShopCustomer>(sql, new { email = new DbString { Value = email, IsAnsi = true } }).AsList();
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
            SELECT c.[CustomerId], c.[Name]
            FROM [{{schema}}].[ShopCustomers] AS c
            """;

        return connection.Query<dynamic>(sql).AsList();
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
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[UnitPrice] > @minPrice
            """;

        return connection.Query<ShopProduct>(sql, new { minPrice }).AsList();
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
        // The named query ShopProduct.Clearance is not part of the input; this condition is inferred from its name and parameter.
        const string sql = """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
            """;

        return connection.Query<ShopProduct>(sql, new { maxPrice }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Code on the Claude Agent SDK): agent identity, general working instructions and environment details (working directory, operating system, shell, date, model name). Not used for the translation; only the model name above comes from it.",
    "Context block attached automatically by Claude Code with the user's e-mail address. Ignored."
  ],
  "assumptions": [
    "`FindCustomerByEmail` is not equivalent to the source if the `Email` column is encrypted. `ShopCustomer.Email` is mapped with `Shop.Infrastructure.EncryptedStringType`, whose code is not in the input, so its encryption and decryption are not reproduced. The query compares the `email` argument with the stored value as it is and returns `Email` as stored. If the column holds ciphertext, a plain-text address finds no row. To restore the behaviour of the source, `email` has to be encrypted before the comparison and `Email` decrypted after the read, with the algorithm and key of that type.",
    "The condition of `FindClearanceProducts` is a guess. The named query `ShopProduct.Clearance` is defined nowhere in the input, so it is inferred from the names: discontinued products (`IsDiscontinued = 1`) with `UnitPrice <= @maxPrice`. Check it against the real definition, including whether the bound is inclusive and whether there is an ORDER BY.",
    "The `tenant` filter on `ShopOrder` is not applied. NHibernate applies a filter only after it is enabled on the session, and nothing in the input enables it, so `FindOrdersSince` returns the orders of all companies. If the application enables the filter elsewhere, the query also needs a `CompanyId` condition and a parameter for it, which the prescribed signature does not have.",
    "`since` is passed as `DbType.DateTime2`. This assumes that the source runs with a SQL Server 2008 or later dialect and the default `sql_types.keep_datetime = false`, where NHibernate 5.7.0 sends `datetime2`. Without the explicit type the parameter would go out as `datetime`, rounded to 1/300 of a second, which can change the rows that match at the boundary of the `DATETIME2(3)` column.",
    "`email` is passed as `varchar` to match the `VARCHAR(200)` column; the parameter type that `EncryptedStringType` uses is unknown.",
    "No ORDER BY was added, because the source queries whose text is in the input have none; the order of the rows is therefore undefined, as in the source.",
    "The entity properties are no longer `virtual`, which only the proxies of NHibernate need. `ShopOrder` and `ShopOrderLine` keep their key-based `Equals` and `GetHashCode`."
  ]
}
```