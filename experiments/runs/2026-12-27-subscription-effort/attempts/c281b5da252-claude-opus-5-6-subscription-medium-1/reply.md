FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // The source maps this column through Shop.Infrastructure.EncryptedStringType, whose code was
    // not part of the input. This property holds the raw column value, without decryption.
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
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    // The mapping's "tenant" filter is not applied: the source method does not enable it.
    private const string Sql = @"
SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[PlacedAt] >= @since;";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2, so that the value is not rounded to the precision of datetime.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).AsList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = @"
SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS l
WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId;";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).AsList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    private const string Sql = @"
SELECT c.[CustomerId], c.[Name], c.[Email]
FROM [{{schema}}].[ShopCustomers] AS c
WHERE c.[Email] = @email;";

    // INCOMPLETE: the source converts both the parameter and the column through
    // Shop.Infrastructure.EncryptedStringType, whose code was not part of the input.
    // Here the parameter is compared as given with the stored value, and Email is returned as stored.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(
            Sql,
            new { email = new DbString { Value = email, IsAnsi = true } }).AsList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql = @"
SELECT c.[CustomerId], c.[Name]
FROM [{{schema}}].[ShopCustomers] AS c;";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query<dynamic>(Sql).AsList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > @minPrice;";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).AsList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // GUESSED: the text of the named query "ShopProduct.Clearance" was not part of the input.
    // The WHERE clause is inferred from the query's name, its parameter and the table's columns;
    // replace it with the predicate of the real named query.
    private const string Sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice;";

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).AsList();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Supplied by the interface, not used for the translation: a system prompt identifying the assistant as a Claude agent built on the Claude Agent SDK, with a note about its writing speed for time estimates",
    "Supplied by the interface, not used for the translation: environment information (working directory, platform, shell, OS version, current date, handling rules for downloaded files)",
    "Supplied by the interface, used only to fill in the model field of this report: the model name and ID",
    "Supplied by the interface, not used: the user's email address"
  ],
  "assumptions": [
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called in ProductRepository.cs, but its definition is in none of the input files. The predicate 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice' is a guess from the query name, the parameter name and the columns. The real query may use another condition, a strict comparison or an ORDER BY. Check it against the real definition before use.",
    "UNRESOLVED - ShopCustomer.Email: the mapping uses the custom type Shop.Infrastructure.EncryptedStringType, whose source (algorithm, key, encoding, parameter type) is not in the input. No encryption or decryption was invented. FindCustomerByEmail compares the given value directly with the stored value and returns Email as stored. If the type really encrypts, passing a plaintext email will normally find no row, and any returned Email will be the ciphertext. For equivalence, the type's conversion must be applied to the parameter before the query and to Email after it.",
    "The email parameter is sent as varchar (DbString with IsAnsi = true) to match the VARCHAR(200) column; the parameter type used by EncryptedStringType is unknown.",
    "The 'tenant' filter on ShopOrder is off by default in NHibernate and acts only when the session enables it. No input code enables it and FindOrdersSince has no company parameter, so the translation returns orders of all companies. If the application enables the filter elsewhere, for example when opening the session, the condition 'CompanyId = @companyId' is missing here and rows of other tenants would be returned.",
    "The since parameter is sent as DbType.DateTime2, on the assumption that the source runs with an NHibernate dialect and driver for SQL Server 2008 or later, which send DateTime values as datetime2.",
    "No query has an ORDER BY in the visible source, so none was added and the row order is not guaranteed.",
    "Shop.hbm.xml has no file of its own in the translation: its table, schema and column mappings are carried by the SQL texts and the entity property names. The virtual modifiers, needed only for NHibernate proxies, were dropped; the Equals and GetHashCode overrides were kept.",
    "Each query class is named after its method with the suffix 'Query', because a C# class cannot contain a method with its own name.",
    "The code was not compiled or run."
  ]
}
```