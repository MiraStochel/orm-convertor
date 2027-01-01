FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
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

    public override int GetHashCode() => System.HashCode.Combine(CompanyId, OrderId);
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

    public override int GetHashCode() => System.HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: FindOrdersSince.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
        FROM [{{schema}}].[ShopOrders]
        WHERE [PlacedAt] >= @since
        ORDER BY [CompanyId], [OrderId]
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
        => connection.Query<ShopOrder>(Sql, new { since }).AsList();
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice]
        FROM [{{schema}}].[ShopOrderLines]
        WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
        ORDER BY [LineNumber]
        """;

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).AsList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    private const string Sql = """
        SELECT [CustomerId], [Name], [Email]
        FROM [{{schema}}].[ShopCustomers]
        WHERE [Email] = @email
        ORDER BY [CustomerId]
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).AsList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql = """
        SELECT [CustomerId], [Name]
        FROM [{{schema}}].[ShopCustomers]
        ORDER BY [CustomerId]
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query(Sql).AsList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        WHERE [UnitPrice] > @minPrice
        ORDER BY [ProductId]
        """;

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).AsList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        WHERE [UnitPrice] <= @maxPrice
        ORDER BY [ProductId]
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).AsList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no C# role in the output form; its table, schema, column and key mapping is carried by the entity classes and the SQL text, so it produces no file.",
    "The named query ShopProduct.Clearance is not defined in any supplied mapping file. FindClearanceProducts assumes the definition 'from ShopProduct p where p.UnitPrice <= :maxPrice' and translates it to UnitPrice <= @maxPrice. This is a guess and must be checked against the real definition; if the definition differs, the translation returns different rows.",
    "The Email property uses the custom type Shop.Infrastructure.EncryptedStringType, whose source is not supplied. Its name suggests that the stored value is transformed (encrypted). The translation reads the column as stored and compares it unchanged in FindCustomerByEmail. If the type transforms the value, ShopCustomer.Email and the result of FindCustomerByEmail differ from NHibernate's; this translation does not reproduce that transformation, because the algorithm and key are unknown.",
    "The filter 'tenant' is defined in the mapping but is never enabled by the source code (no EnableFilter call), so no CompanyId restriction is applied to FindOrdersSince.",
    "Each query class has a unique name (for example FindOrdersSinceQuery), because the three source repository classes would otherwise each hold several methods, and one file per query needs unique type names in one assembly. The method names and parameter names are kept as in the source.",
    "The entity classes are plain: the NHibernate 'virtual' modifiers are dropped. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept, since they do not conflict with plain entity classes; they use System.HashCode fully qualified so that no using directive is needed.",
    "String properties are initialised to string.Empty so that non-nullable reference types compile without warnings; the database columns are NOT NULL, so no database value is replaced.",
    "ORDER BY clauses on the primary-key columns are added so that the result order is defined. The NHibernate queries have no ORDER BY, so their order is not guaranteed; the added order is the likely clustered-index order of the unfiltered scans.",
    "The DateTime parameter 'since' is sent by Dapper as DbType.DateTime, which matches NHibernate's DateTime type for the parameter (SqlDbType.DateTime). The DateTime Kind is passed unchanged.",
    "The decimal parameters minPrice and maxPrice are sent by Dapper as DbType.Decimal with the precision and scale inferred by SqlClient; NHibernate's decimal parameter type may have a different default scale, which matters only for values with more decimal places than the column (4).",
    "The string parameter email is sent as NVARCHAR, as NHibernate's String type does; the Sku column is VARCHAR and is read as string.",
    "FindCustomerNames returns List<dynamic> rows built by Dapper's dynamic mapping, with the columns CustomerId and Name; the source's object[] rows are not reproduced.",
    "Dapper maps columns to properties by case-insensitive name, as its default settings do; each column name equals the property name of its entity class.",
    "Column and table names are written in square brackets, and the schema placeholder {{schema}} is written in every table reference.",
    "The output files are the translation only; no repository class, no configuration and no connection string are produced, as the form requires.",
    "No tool, web search, file access or code execution was used; no external context was supplied beyond this message."
  ]
}
```