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

FILE: FindOrdersSinceQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.PlacedAt >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
        => connection.Query<ShopOrder>(Sql, new { since }).ToList();
}
```

FILE: FindOrderLinesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = """
        SELECT l.CompanyId, l.OrderId, l.LineNumber, l.ProductId, l.Quantity, l.UnitPrice
        FROM [{{schema}}].[ShopOrderLines] AS l
        WHERE l.CompanyId = @companyId AND l.OrderId = @orderId
        """;

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
}
```

FILE: FindCustomerByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    private const string Sql = """
        SELECT c.CustomerId, c.Name, c.Email
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.Email = @email
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).ToList();
}
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql = """
        SELECT c.CustomerId, c.Name
        FROM [{{schema}}].[ShopCustomers] AS c
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query(Sql).ToList();
}
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql = """
        SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.UnitPrice > @minPrice
        """;

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
}
```

FILE: FindClearanceProductsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    private const string Sql = """
        SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.IsDiscontinued = 1 AND p.UnitPrice <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query 'ShopProduct.Clearance' is not in the input. Its definition is unknown. FindClearanceProducts uses 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice', guessed from the name 'Clearance' and the parameter 'maxPrice'. This is the main risk: if the real named query differs, the rows will differ and the SQL must be replaced.",
    "The Email property uses the custom type Shop.Infrastructure.EncryptedStringType, whose source is not in the input. Its encryption is not reproduced. FindCustomerByEmail compares the plain column with the given value and returns the stored value unchanged. It matches and returns the same rows only if Email is stored unencrypted or the type is a no-op. Otherwise the results will differ from NHibernate's.",
    "The 'tenant' filter (condition CompanyId = :companyId) is defined but enabled by no source method, so no CompanyId filter is applied in any query.",
    "HQL queries in the input have no ORDER BY, so the SQL has none either. The order of rows is unspecified, and the caller should compare rows as sets or sort them.",
    "Each table's columns are assumed to have the types that the mapping implies (for example, PlacedAt as a datetime type, Sku as varchar, and all columns NOT NULL, as the not-null attributes say). The column types of the database are not known to the translation.",
    "Email, Name and Sku are read as string. The entity string properties are initialized to string.Empty only to avoid nullable warnings; this does not change the values that Dapper assigns.",
    "Entity classes drop the 'virtual' modifiers, which NHibernate proxies need and Dapper does not. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept, so the entities keep their source equality semantics.",
    "Query classes are named after their methods with the suffix 'Query' (for example FindOrdersSinceQuery), because a C# member cannot have the name of its enclosing type. The file names match the class names.",
    "FindCustomerNames returns List<dynamic> rows built by Dapper from the aliases CustomerId and Name (the source has no aliases, so the column names are used).",
    "Table names are written as [{{schema}}].[TableName] in the SQL text, with brackets, so that the schema placeholder is replaced by a valid identifier.",
    "Parameter values are passed as anonymous objects with the same names as the method parameters (for example new { since }). DateTime and decimal parameters are sent with Dapper's default SqlClient type inference, and no explicit precision or type is set. Comparisons of DateTime values depend on the column type and on the type SqlClient infers, which is assumed to match NHibernate's behaviour.",
    "No transaction, connection setup or command timeout is set in the translated code; the caller supplies them."
  ]
}
```