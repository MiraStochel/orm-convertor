FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    // Mapped in Shop.hbm.xml with the custom type Shop.Infrastructure.EncryptedStringType,
    // whose implementation is not part of the input. Values are read as stored.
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
using System;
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
        ORDER BY [LineNumber]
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
    // The source maps Email with Shop.Infrastructure.EncryptedStringType, which encrypts the
    // bound parameter and decrypts the stored value. That type is not in the input, so this
    // query compares the plain argument with the stored value and does not decrypt on read.
    private const string Sql = """
        SELECT [CustomerId], [Name], [Email]
        FROM [{{schema}}].[ShopCustomers]
        WHERE [Email] = @email
        ORDER BY [CustomerId]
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
        ORDER BY [CustomerId]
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
        ORDER BY [ProductId]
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
    // The named query "ShopProduct.Clearance" is not defined in the input. This SQL is an assumed
    // definition and must be checked against the real named query.
    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        WHERE [UnitPrice] <= @maxPrice
        ORDER BY [ProductId]
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and its roles are not in the allowed set, so it gets no file. The schema, table and column names are carried by the SQL texts, each written with {{schema}}.",
    "Shop.cs is translated to one file holding the four entity classes. The 'virtual' modifiers are removed because there are no proxies. Equals and GetHashCode are kept. String properties default to string.Empty for nullable reference types.",
    "The tenant filter (filter-def 'tenant' on ShopOrder and ShopOrderLine) is not enabled by any of the source methods, so no CompanyId predicate is added beyond the ones the HQL states.",
    "ShopCustomer.Email uses the custom type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. NHibernate encrypts the bound parameter and decrypts values on read; Dapper does neither. FindCustomerByEmail therefore compares the plain argument with the stored value, and returns the stored value unchanged. It returns the same rows as the source only if the stored Email values are plaintext, or if the caller passes the value in the stored (encrypted) form. This is unverified and may differ.",
    "The named query 'ShopProduct.Clearance' used by FindClearanceProducts is not defined in any input file. The translation assumes the definition 'UnitPrice <= @maxPrice' with no condition on IsDiscontinued. The real definition may differ, so the rows may differ.",
    "The source HQL has no ORDER BY, so row order is unspecified. ORDER BY clauses were added (clustered primary-key order, or LineNumber for order lines) to make the order deterministic. These clauses do not change the set of rows.",
    "The DateTime parameter is sent as a C# DateTime by Dapper. NHibernate may send it with a different SQL type (datetime or datetime2), and the precision of the comparison with DATETIME2(3) could then differ at the millisecond level. Equal results are assumed for the data.",
    "The decimal parameters are sent with the precision of the C# value. NHibernate's default decimal parameter scale may round them, so the results are assumed to be equal for arguments with at most four decimal places, the scale of the DECIMAL(18,4) columns.",
    "FindCustomerNames returns List<dynamic> rows built by Dapper; the keys are the column names CustomerId and Name, in select order.",
    "Each query file holds its own static class (for example FindOrdersSinceQuery) so that the class names do not collide across files. The methods keep the names of the source methods and take the parameter names of the source methods.",
    "The translated code only reads. No transaction, session filter or connection handling is added; the caller supplies an open SqlConnection.",
    "Implicit usings System, System.Collections.Generic and System.Linq are relied on for List<T>, ToList and DateTime. Only System.Data and Dapper are added as usings in the query files, and System is added where DateTime is used."
  ]
}
```