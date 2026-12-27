FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    // Holds the column value as stored; the source mapping converts it with EncryptedStringType.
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
        // The filter "tenant" of the source mapping is not applied: nothing in the source enables it.
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [PlacedAt] >= @since
            """;

        // DATETIME2 as NHibernate 5 sends it; without the type the value would go out as DATETIME, rounded to 1/300 s.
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
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [CompanyId] = @companyId
              AND [OrderId] = @orderId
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
        // The source maps Email with EncryptedStringType, whose code is not available:
        // the value is compared as passed, without encryption.
        const string sql = """
            SELECT [CustomerId], [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] = @email
            """;

        // The column is VARCHAR, so the parameter is sent as VARCHAR too.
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
            SELECT [CustomerId], [Name]
            FROM [{{schema}}].[ShopCustomers]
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
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [UnitPrice] > @minPrice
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
        // Assumed conditions: the text of the named query "ShopProduct.Clearance" is not available.
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 1
              AND [UnitPrice] <= @maxPrice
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
    "System prompt of the interface (Claude Agent SDK / Claude Code): model name, environment details such as working directory, operating system, shells and date, and general working instructions. Only the model name was used, for this report; the rest was ignored for the translation.",
    "The user's email address, attached automatically by the interface. It was ignored, and its value is not repeated here."
  ],
  "assumptions": [
    "FindCustomerByEmail is not confirmed equivalent to the source. Shop.hbm.xml maps ShopCustomer.Email with the custom type Shop.Infrastructure.EncryptedStringType, whose code is not in the input, so its algorithm, key and encoding are unknown. The translation neither encrypts nor decrypts: it compares the Email column with the value of email as passed and returns the column value as stored. If the column holds encrypted text, the query will not find a customer by the plain address and ShopCustomer.Email will hold the encrypted text. The logic of that type then has to be added for the parameter and for the returned property.",
    "FindClearanceProducts is a guess. The source calls the named query ShopProduct.Clearance, whose text is not in the input (Shop.hbm.xml contains no query element). From the names of the method, the parameter and the columns I assumed: from ShopProduct p where p.IsDiscontinued = true and p.UnitPrice <= :maxPrice, without an order. It has to be compared with the real definition before use.",
    "FindOrdersSince returns the orders of all companies. Shop.hbm.xml defines the filter tenant (CompanyId = :companyId) on ShopOrder, but an NHibernate filter applies only after session.EnableFilter, nothing in the input calls it, and the method has no company parameter. If the application enables the filter on its sessions elsewhere, the source returns the orders of one company only, and the translation lacks the condition CompanyId = @companyId and would expose orders of other tenants.",
    "The parameter since is sent as DATETIME2, because NHibernate 5 does so with its dialects for SQL Server 2008 and later. The NHibernate configuration is not in the input, so I assumed such a dialect and the default value false of sql_types.keep_datetime. Without an explicit type the value would be sent as DATETIME, which rounds to 1/300 second and can change which rows match.",
    "The parameter email is sent as VARCHAR (DbString with IsAnsi) to match the column type VARCHAR(200). The parameter type that EncryptedStringType uses is unknown.",
    "Shop.hbm.xml has no counterpart file: Dapper maps columns to properties by name, and the schema and table names stand in the SQL texts.",
    "The entity properties are no longer virtual, because Dapper creates no proxies. Equals and GetHashCode of ShopOrder and ShopOrderLine are kept from the source. String properties are initialised with null! only to satisfy the nullable analysis.",
    "Each query method stands in a static class named after the method with the suffix Query, because a C# member cannot have the same name as its enclosing class.",
    "The HQL queries in the input have no order by clause, so the SQL has none and the order of the returned rows is not guaranteed.",
    "The code was neither compiled nor run, because rule 1 forbids running code."
  ]
}
```