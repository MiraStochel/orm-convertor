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
using System;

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
using System;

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
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
        FROM [{{schema}}].[ShopOrders]
        WHERE [PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
        => connection.Query<ShopOrder>(Sql, new { since }).ToList();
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
        """;

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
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
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).ToList();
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
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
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
        """;

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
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
        WHERE [IsDiscontinued] = 1 AND [UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EncryptedStringType (Shop.Infrastructure, assembly not supplied) is not translatable: its implementation is unknown. Email is mapped as a plain string and both the read and the comparison in FindCustomerByEmail use the raw stored value. This matches the source only if the stored values are plain text or the type is a pass-through; if it encrypts or decrypts, rows will differ.",
    "The named query ShopProduct.Clearance is not defined in any supplied mapping, so its HQL is unknown. Assumed definition: products with IsDiscontinued = 1 and UnitPrice <= maxPrice, returned as ShopProduct rows with no ORDER BY. If the real definition differs, FindClearanceProducts differs too.",
    "The tenant filter on ShopOrder (condition CompanyId = :companyId) is only applied by NHibernate when the session enables it. The source methods do not enable it, so FindOrdersSince is assumed to run with no filter and returns orders of all companies; FindOrderLines filters explicitly by companyId, as the source does.",
    "The HQL queries have no ORDER BY, so the SQL has none either; row order is assumed to follow the clustered primary key order as SQL Server returns it.",
    "The DateTime parameter since and the decimal parameters are passed as plain anonymous-object values, so the SQL Server parameter types are the ones the provider infers from the .NET values, as NHibernate's parameters are; no explicit DbType or CAST is added.",
    "String comparison of the VARCHAR column Email with an NVARCHAR parameter follows the provider's default for string parameters, as in the NHibernate source; collation is taken from the database as is.",
    "FindCustomerNames returns List<dynamic> rows (Dapper DapperRow) with the columns CustomerId and Name, in that order, in place of object[] rows.",
    "Entity classes drop the virtual modifiers, which NHibernate needed for proxies and which Dapper does not use; string properties are initialised to string.Empty for nullable reference types; the Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept unchanged.",
    "Each entity class is in its own file, named after the class; each query is in its own file, with one static class named after the query plus the suffix Query, and one public static method named after the source method.",
    "The schema placeholder {{schema}} is written into every table reference in the SQL text, as the instructions require; the tables are not created, altered or dropped.",
    "The mapping of ShopOrder and ShopOrderLine composite keys is expressed only through the column names used in the SQL; Dapper needs no key metadata for these reads."
  ]
}
```