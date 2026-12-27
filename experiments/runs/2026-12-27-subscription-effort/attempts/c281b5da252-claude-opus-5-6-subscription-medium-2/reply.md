FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // The source maps this column through Shop.Infrastructure.EncryptedStringType, whose code
    // is not part of the input. This property holds the value exactly as stored in the column.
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
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    // The mapping's "tenant" filter is not applied: the source never enables it.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2 so that the value is not rounded to the precision of datetime.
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
    private const string Sql = """
        SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS l
        WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId
        """;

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
    // UNVERIFIED: the source converts Email with Shop.Infrastructure.EncryptedStringType, whose
    // code is not part of the input. Here the parameter is compared with the stored value as it
    // is, and Email is returned as stored; nothing is encrypted or decrypted.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[Email]
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.[Email] = @email
        """;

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
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name]
        FROM [{{schema}}].[ShopCustomers] AS c
        """;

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
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[UnitPrice] > @minPrice
        """;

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
    // UNVERIFIED: the text of the named query "ShopProduct.Clearance" is not part of the input.
    // This WHERE clause is a guess from the query's name, its parameter and the table's columns;
    // replace it with the condition of the real named query.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
        """;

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
    "System prompt of the interface (Claude Agent SDK): general instructions, a note on writing speed, and environment details (working directory, platform, shell, operating system, model name, current date); not used for the translation, except the model name for this report",
    "A system reminder with the user's email address, attached by the interface; ignored"
  ],
  "assumptions": [
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called in ProductRepository.cs but its definition is in none of the input files. The condition IsDiscontinued = 1 AND UnitPrice <= @maxPrice is a guess from the query name, the parameter name and the columns. The real query may use other conditions, a strict comparison or an ORDER BY, so equal results are not assured until its text is checked.",
    "UNRESOLVED - ShopCustomer.Email: the mapping uses the user type Shop.Infrastructure.EncryptedStringType, whose code, algorithm and key are not in the input. The translation neither encrypts nor decrypts: Email is returned as stored, and FindCustomerByEmail compares the parameter with the stored value. If the type really transforms the value, Email will hold the stored (encrypted) text and FindCustomerByEmail will not find a customer by a plain-text address; the conversion must then be added to the parameter and to the value read.",
    "The filter 'tenant' on ShopOrder is defined in the mapping, but NHibernate applies a filter only when the session enables it, and no input code does so. FindOrdersSince therefore returns the orders of all companies. If the application enables the filter elsewhere, the condition CompanyId = @companyId is missing here, and the prescribed method signature has no parameter for it.",
    "The parameter since is sent as datetime2, on the assumption that the source runs with a SQL Server 2008 or later dialect of NHibernate, which does the same; this avoids the rounding of the datetime type.",
    "The parameter email is sent as varchar, matching the column type; the parameter type used by EncryptedStringType is unknown.",
    "No query with a visible definition has an ORDER BY, so none was added and the row order is not defined.",
    "The modifier virtual was removed from the entity properties because Dapper needs no proxies; the Equals and GetHashCode overrides were kept, and non-nullable strings are initialised with string.Empty for nullable reference types.",
    "Each static class is named after its method with the suffix Query, because a C# class cannot contain a method of its own name.",
    "The code was not compiled or run."
  ]
}
```