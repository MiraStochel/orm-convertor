FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // UNRESOLVED: holds the column value as stored. The source maps this property
    // through Shop.Infrastructure.EncryptedStringType, whose code is not part of the input.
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
    // UNRESOLVED: this query returns the orders of ALL companies. The mapping declares
    // a "tenant" filter (CompanyId = :companyId) on ShopOrder. The input neither enables
    // it nor gives its value, but the source query returns other rows than this one, so
    // the filter is probably enabled where the session is opened. If so, this must be
    // added to the WHERE clause, with the company of the caller:
    //     AND o.[CompanyId] = @companyId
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

    // UNRESOLVED: the source converts the parameter and the column through
    // Shop.Infrastructure.EncryptedStringType, which is not part of the input.
    // No conversion takes place here, and the rows are known to differ from the
    // source. To match it, convert email with that type's logic before the query
    // and convert Email of every returned row back after it.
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
    // UNRESOLVED: the text of the named query "ShopProduct.Clearance" is not part of
    // the input. This WHERE clause is a guess from the query's name, its parameter and
    // the table's columns. The same condition with <= is known to return other rows than
    // the source; the strict comparison is a second guess and has not been confirmed.
    // Replace it with the condition of the original query.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] < @maxPrice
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
    "OVERALL: the three queries the check found to differ depend on information that is not in the input, so none of them is known to be corrected. FindOrdersSince and FindCustomerByEmail run the same SQL as before and must be expected to differ again; FindClearanceProducts has a new but unconfirmed condition. What is needed: the code that opens the session and enables filters, the source of Shop.Infrastructure.EncryptedStringType with its key, and the text of the named query 'ShopProduct.Clearance'.",
    "UNRESOLVED - FindOrdersSince: the mapping declares a filter 'tenant' (CompanyId = :companyId) on ShopOrder. NHibernate filters are off unless a session enables them, and nothing in the input does so. Because the check found other rows, the most likely cause is that the filter is enabled where the session is opened, outside the input; the check does not state the cause. The company id is not in the input and the prescribed signature has no parameter for it, so no value was invented. As written, the query returns the orders of all companies, which in a multi-tenant application exposes rows of other tenants. The probable correction is AND o.[CompanyId] = @companyId with the caller's company.",
    "UNRESOLVED - ShopCustomer.Email and FindCustomerByEmail: the property is mapped with Shop.Infrastructure.EncryptedStringType, whose algorithm and key are not in the input. The query compares the parameter with the stored value unchanged and returns Email as stored, which the check found to differ from the source. To match, email must be converted before the query and Email of each row after it, with the logic of that type. No encryption was made up.",
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called by ProductRepository but defined nowhere in the input. The earlier guess, IsDiscontinued = 1 AND UnitPrice <= @maxPrice, was refuted by the check. It was replaced with IsDiscontinued = 1 AND UnitPrice < @maxPrice, which is also only a guess: the real query may treat IsDiscontinued differently, use other conditions or have an ordering.",
    "FindOrdersSince: the parameter is sent as datetime2, because NHibernate 5 keeps fractional seconds and is assumed to run with a SQL Server 2008 or later dialect and without sql_types.keep_datetime. The default datetime parameter would round the value.",
    "Decimal parameters are sent as decimal(28,5), which from memory is the default precision and scale of NHibernate's SQL Server driver; this was not verified against its source. It matters only for arguments with more than five decimal places or outside that range.",
    "The email parameter is sent as varchar (DbString with IsAnsi = true) to match the VARCHAR(200) column; the parameter type the custom NHibernate type uses is unknown.",
    "No source query whose text is given has an ORDER BY, so none was added and the row order is undefined, as in the source.",
    "The virtual modifiers were dropped because only NHibernate proxies need them. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine were kept. String properties are initialised with string.Empty to satisfy nullable reference types; their columns are NOT NULL.",
    "Each query class is named after its method with the suffix 'Query', because a C# class cannot contain a method with its own name.",
    "This version was not compiled or run. Apart from comments, it differs from the checked version only in the comparison operator of FindClearanceProducts."
  ]
}
```