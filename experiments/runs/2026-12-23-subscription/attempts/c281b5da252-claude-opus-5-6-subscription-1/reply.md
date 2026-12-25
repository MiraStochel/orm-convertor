FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Holds the column value as stored: the source maps this property through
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

FILE: FindOrdersSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    // The mapping's "tenant" filter is not applied: NHibernate filters are off
    // until a session enables them, and the source method does not enable it.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2: a datetime parameter would round to 1/300 of a second.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).ToList();
    }
}
```

FILE: FindOrderLinesQuery.cs | CSharpQuery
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

FILE: FindCustomerByEmailQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[Email]
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.[Email] = @email
        """;

    // The source converts the parameter and the column through
    // Shop.Infrastructure.EncryptedStringType, which is not part of the input.
    // Here no conversion takes place: email is compared with the stored value.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(
            Sql,
            new { email = new DbString { Value = email, IsAnsi = true } }).ToList();
}
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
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

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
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
        // NHibernate's SQL Server driver sends decimal parameters as decimal(28,5).
        var parameters = new DynamicParameters();
        parameters.Add("minPrice", minPrice, DbType.Decimal, precision: 28, scale: 5);

        return connection.Query<ShopProduct>(Sql, parameters).ToList();
    }
}
```

FILE: FindClearanceProductsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // ASSUMPTION: the text of the named query "ShopProduct.Clearance" is not part
    // of the input. This WHERE clause is a guess from the query's name, its
    // parameter and the table's columns; check it against the original query.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        // NHibernate's SQL Server driver sends decimal parameters as decimal(28,5).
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
    "Supplied by the interface, not used for the translation: a system prompt identifying the assistant as a Claude agent built on the Claude Agent SDK, with an instruction about time estimates and the model name (the model name is used only in this report)",
    "Supplied by the interface, not used: a reminder containing the user's account email address",
    "Supplied by the interface, not used: environment information (working directory, operating system, shell, handling rules for downloaded files, current date)"
  ],
  "assumptions": [
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called by ProductRepository but defined nowhere in the input (Shop.hbm.xml has no <query> or <sql-query> element). The condition IsDiscontinued = 1 AND UnitPrice <= @maxPrice is a guess from the name, the parameter and the columns. The real query may use another condition, a strict comparison or an ordering, so equality of the rows is not assured until the text is checked against the original.",
    "UNRESOLVED - ShopCustomer.Email and FindCustomerByEmail: the property is mapped with Shop.Infrastructure.EncryptedStringType, whose source, algorithm and key are not in the input, so its conversion could not be translated. The Dapper code reads the column as stored and compares the email parameter with the stored value unchanged. If the type really encrypts, a plain-text email finds no row and Email holds the stored ciphertext instead of the decrypted value. To match the source, the parameter must be converted before the query and Email after it, with the logic of that type.",
    "FindOrdersSince: the mapping declares a filter 'tenant' (CompanyId = :companyId) on ShopOrder. NHibernate filters are disabled unless a session enables them, and nothing in the input calls EnableFilter, so the translation returns the orders of all companies. If the application enables the filter elsewhere, for example where it opens the session, this query lacks the restriction CompanyId = @companyId and would return rows of other tenants; the prescribed signature has no parameter for it.",
    "FindOrdersSince: the parameter is sent as datetime2, because NHibernate 5 keeps fractional seconds and is assumed to run with a SQL Server 2008 or later dialect and without sql_types.keep_datetime. The default datetime parameter would round the value.",
    "Decimal parameters are sent as decimal(28,5), which from memory is the default precision and scale of NHibernate's SQL Server driver; this was not verified. It matters only for arguments with more than five decimal places or outside that range.",
    "The email parameter is sent as varchar (DbString with IsAnsi = true) to match the VARCHAR(200) column; the parameter type the custom NHibernate type uses is unknown.",
    "No source query whose text is given has an ORDER BY, so none was added and the row order is undefined, as in the source.",
    "The virtual modifiers were dropped because only NHibernate proxies need them. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine were kept. String properties are initialised with string.Empty to satisfy nullable reference types; their columns are NOT NULL.",
    "Each query class is named after its method with the suffix 'Query', because a C# class cannot contain a method with its own name.",
    "The code was not compiled or run."
  ]
}
```