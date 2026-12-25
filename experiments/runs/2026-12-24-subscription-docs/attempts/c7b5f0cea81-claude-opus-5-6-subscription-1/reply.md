FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // The column value exactly as stored. The source maps this property with
    // Shop.Infrastructure.EncryptedStringType, whose code is not part of the input.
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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    // The mapping declares a filter "tenant" (CompanyId = :companyId) on ShopOrder.
    // NHibernate applies it only where the session enables it, and the input never does,
    // so this query reads the orders of all companies, as the source does.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // datetime2 keeps the full precision of the value; the default would be datetime,
        // which rounds to 1/300 of a second.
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
    private const string Sql = """
        SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS l
        WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId
        """;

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
    // The source converts Email with Shop.Infrastructure.EncryptedStringType, whose code is not
    // part of the input. No conversion happens here: @email is compared with the stored value
    // and the stored value is returned. If the column holds ciphertext, the parameter has to be
    // encrypted before the call and the Email of the rows decrypted after it.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[Email]
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.[Email] = @email
        """;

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
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name]
        FROM [{{schema}}].[ShopCustomers] AS c
        """;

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
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[UnitPrice] > @minPrice
        """;

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        // decimal(28,5) is the type NHibernate's SQL Server driver gives a decimal parameter
        // whose mapping declares no precision and scale.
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
    // ASSUMED: the source runs the named query "ShopProduct.Clearance", whose text is not part of
    // the input. The WHERE clause is inferred from the names of the query, its parameter and the
    // columns; check it against the real definition.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        // decimal(28,5) is the type NHibernate's SQL Server driver gives a decimal parameter
        // whose mapping declares no precision and scale.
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
    "The interface supplied the user's email address as account context; it was not used, and its value is not repeated here.",
    "The interface supplied environment information (agent framework, working directory, platform, shell, operating system, current date, model name) and general instructions on handling files and commands; only the model name was used, for this report."
  ],
  "assumptions": [
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called by the source, but its definition is in none of the input files. Its text was guessed from the names as 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice'. The real query may use another condition, a strict comparison or an ORDER BY, so its rows are not confirmed to match and the definition must be checked.",
    "UNRESOLVED - ShopCustomer.Email: the mapping uses the custom type Shop.Infrastructure.EncryptedStringType, whose code, algorithm and key are not in the input and whose assembly the caller does not reference. The translation neither encrypts nor decrypts: FindCustomerByEmail compares the parameter with the stored column value and returns the stored value. If the column holds ciphertext, a plain-text email will probably find no row, and any row returned carries the ciphertext. In that case the type's conversion must be added to the parameter and to the result.",
    "The email parameter is sent as varchar (DbString with IsAnsi = true) because the column is VARCHAR(200); the parameter type the custom type would use is unknown. No Length is set, so that a longer value is not cut to the column length.",
    "The filter 'tenant' on ShopOrder is declared in the mapping, but no input code enables it, and NHibernate filters are off by default. FindOrdersSince therefore returns the orders of all companies. If the application enables the filter on its sessions elsewhere, the query needs the additional condition CompanyId = @companyId and a parameter for it; without it, orders of other tenants would be returned.",
    "The parameter since is sent as datetime2, on the assumption that the source runs with a SQL Server 2008 or later dialect and its driver, where NHibernate 5 sends DateTime values as datetime2 with their fractional seconds.",
    "The decimal parameters are sent as decimal(28,5), which from my knowledge of NHibernate's SQL Server driver is its default for a decimal without a mapped precision and scale; values with more than five decimal places are rounded as in the source. This was not verified by running code.",
    "No query of the visible source has an ORDER BY, so none was added and the order of the rows is not defined.",
    "The virtual modifiers, which NHibernate needs for its proxies, were dropped; the overrides of Equals and GetHashCode were kept. String properties are initialised with an empty string to compile without nullable warnings; their columns are NOT NULL.",
    "Each static class is named after its method with the suffix 'Query', because a C# class cannot contain a method with the name of the class.",
    "The code was neither compiled nor run."
  ]
}
```