FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // Holds the raw column value. The source maps this column through
    // Shop.Infrastructure.EncryptedStringType, whose code is not part of the input.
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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    // The mapping's "tenant" filter (CompanyId = :companyId) is not applied:
    // NHibernate filters are off until a session enables them, and the input never does.
    private const string Sql = @"
SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[PlacedAt] >= @since;";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // datetime2, as NHibernate sends it; datetime would round to 1/300 second.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = @"
SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS l
WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId;";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // INCOMPLETE: the source converts Email through Shop.Infrastructure.EncryptedStringType,
    // which is not part of the input. Here the parameter is compared with the stored value
    // as it is, and Email is returned as stored. If the column holds ciphertext, encrypt
    // the parameter before the query and decrypt Email in the returned rows.
    private const string Sql = @"
SELECT c.[CustomerId], c.[Name], c.[Email]
FROM [{{schema}}].[ShopCustomers] AS c
WHERE c.[Email] = @email;";

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(
            Sql,
            new { email = new DbString { Value = email, IsAnsi = true } }).ToList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql = @"
SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name]
FROM [{{schema}}].[ShopCustomers] AS c;";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > @minPrice;";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        // decimal(28,5) is the default NHibernate's SQL Server driver gives a decimal parameter.
        var parameters = new DynamicParameters();
        parameters.Add("minPrice", minPrice, DbType.Decimal, precision: 28, scale: 5);

        return connection.Query<ShopProduct>(Sql, parameters).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // GUESSED: the source runs the named query "ShopProduct.Clearance", whose text is not
    // part of the input. The WHERE clause is inferred from the names of the query, its
    // parameter and the columns; replace it with the real definition before relying on it.
    private const string Sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice;";

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        // decimal(28,5) is the default NHibernate's SQL Server driver gives a decimal parameter.
        var parameters = new DynamicParameters();
        parameters.Add("maxPrice", maxPrice, DbType.Decimal, precision: 28, scale: 5);

        return connection.Query<ShopProduct>(Sql, parameters).ToList();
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
    "The interface supplied a system prompt (Claude Agent SDK agent, with a note on time estimates and handling of downloaded files); not used for the translation.",
    "The interface supplied environment details (working directory, operating system, shell, current date, model name); only the model name was used, for this report.",
    "The interface supplied the user's email address; ignored."
  ],
  "assumptions": [
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called by ProductRepository.cs but defined nowhere in the input. Its WHERE clause (IsDiscontinued = 1 AND UnitPrice <= @maxPrice) is a guess from the names, not a translation. The real definition may use another predicate, a strict comparison or an ORDER BY; it must be checked against the original.",
    "UNRESOLVED - ShopCustomer.Email / FindCustomerByEmail: the mapping uses the custom type Shop.Infrastructure.EncryptedStringType, whose code, algorithm and key are not in the input. The translation compares the parameter with the stored value and returns the stored value, without encryption or decryption. If the column holds ciphertext, a plaintext argument will normally find no row and Email will differ from the source; the conversion must be added around the query.",
    "The Email parameter is sent as varchar to match the VARCHAR(200) column; the parameter type used by EncryptedStringType is unknown.",
    "The 'tenant' filter on ShopOrder is not applied in FindOrdersSince: NHibernate filters are disabled unless the session calls EnableFilter, and no code in the input does. If the application enables it elsewhere, the source returns only one company's orders, and the translation needs a companyId parameter and the predicate CompanyId = @companyId; without them it returns the orders of all companies.",
    "The since parameter is sent as datetime2, on the assumption that the source uses an NHibernate dialect for SQL Server 2008 or later with its default settings.",
    "Decimal parameters are sent as decimal(28,5), which from memory is the default of NHibernate's SQL Server driver; it matters only for arguments with more than five decimal places.",
    "No source query with visible text has an ORDER BY, so none was added and row order is not guaranteed.",
    "The entity properties are no longer virtual, because Dapper creates no proxies; the Equals and GetHashCode overrides are kept. Non-nullable string properties are initialised with null! to compile cleanly with nullable reference types enabled.",
    "Each query class is named after its method with the suffix 'Query', because a C# class cannot contain a method with its own name.",
    "The code was neither compiled nor run."
  ]
}
```