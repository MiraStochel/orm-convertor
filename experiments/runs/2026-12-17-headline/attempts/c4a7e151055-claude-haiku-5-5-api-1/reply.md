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

FILE: FindOrdersSince.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM {{schema}}.ShopOrders
            WHERE PlacedAt >= @since
            """;
        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice
            FROM {{schema}}.ShopOrderLines
            WHERE CompanyId = @companyId AND OrderId = @orderId
            """;
        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = """
            SELECT CustomerId, Name, Email
            FROM {{schema}}.ShopCustomers
            WHERE Email = @email
            """;
        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = """
            SELECT CustomerId, Name
            FROM {{schema}}.ShopCustomers
            """;
        return connection.Query(sql).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            WHERE UnitPrice > @minPrice
            """;
        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            WHERE UnitPrice <= @maxPrice
            """;
        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose source is not given. NHibernate encrypts on write and decrypts on read; Dapper does neither. ShopCustomer.Email therefore holds the stored (encrypted) value, and FindCustomerByEmail compares the plaintext parameter with the stored column, so it returns rows only if the stored values are plaintext. This gap is not closed: the encryption algorithm and key handling are unknown. The caller must supply the encryption (for example by encrypting the parameter and decrypting the column) before the email results can match the source.",
    "The named query ShopProduct.Clearance is not in the input and its HQL is unknown. FindClearanceProducts is translated as SELECT ... FROM ShopProducts WHERE UnitPrice <= @maxPrice. This is a guess (operator and any IsDiscontinued condition are unverified) and must be checked against the real named query.",
    "The filter 'tenant' (condition CompanyId = :companyId) is defined on ShopOrder, but no source query enables it through EnableFilter, so no tenant condition is applied to ShopOrders in FindOrdersSince. The filter is not translated.",
    "The source HQL has no ORDER BY, so the translated SQL has none either. Row order is not guaranteed; the caller should compare the results as sets or add an ORDER BY.",
    "Table names come from the mapping (ShopCustomers, ShopProducts, ShopOrders, ShopOrderLines) and are written as {{schema}}.TableName without brackets. Column names equal the property names, so Dapper maps them by name.",
    "Sku (type AnsiString) and Name/Email/ProductName (type String) are read as C# string. Non-null string properties are initialised to string.Empty to satisfy nullable reference types.",
    "The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept unchanged. The virtual modifiers are removed, since Dapper does not need them.",
    "Each query returns a list of its entity, except FindCustomerNames, which returns List<dynamic> via the non-generic Dapper Query, as the task requires.",
    "Each query is a separate static class named <Method>Query, so the class names stay unique within the single namespace Shop.",
    "Parameters are passed as anonymous objects with the source parameter names. Dapper infers the SQL types from the .NET values; no explicit DbType is set.",
    "The mapping's filter-def and the assembly/namespace attributes of the hbm.xml file have no counterpart in the translation."
  ]
}
```