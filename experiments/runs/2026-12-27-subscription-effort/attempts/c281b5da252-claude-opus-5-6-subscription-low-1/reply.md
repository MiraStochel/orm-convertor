FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // The source maps this column through Shop.Infrastructure.EncryptedStringType, which is not
    // part of the input. This property holds the value exactly as it is stored in the column.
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
    // The mapping declares the filter "tenant" on ShopOrder, but the source method never enables it,
    // so the query returns the orders of every company.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2: the default, datetime, would round the value to 1/300 of a second.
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
    // UNRESOLVED: the source converts Email through Shop.Infrastructure.EncryptedStringType, which is
    // not part of the input. Here the parameter is compared with the stored value as it is, and Email
    // is returned as stored: nothing is encrypted or decrypted.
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
        // Precision 28 and scale 5 are the defaults NHibernate's SQL Server driver gives a decimal parameter.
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
    // UNRESOLVED: the text of the named query "ShopProduct.Clearance" is not part of the input.
    // The WHERE clause is a guess from the names of the query, its parameter and the columns;
    // replace it with the condition of the original query.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        // Precision 28 and scale 5 are the defaults NHibernate's SQL Server driver gives a decimal parameter.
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
    "System prompt of the interface (Claude Agent SDK): role text, a note on writing speed and time estimates, and handling rules for files and shell commands; not used for the translation",
    "Environment details supplied by the interface: working directory, platform, shell, operating system version, model name, knowledge cutoff, current date; only the model name was used, for this report",
    "The user's email address, attached automatically by the interface; ignored"
  ],
  "assumptions": [
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called in ProductRepository.cs, but its text is in none of the input files. The condition 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice' is a guess from the names, not a translation. The original may use another condition, another comparison operator or an ordering. Check it against the original definition before use.",
    "UNRESOLVED - ShopCustomer.Email: the mapping uses the custom type Shop.Infrastructure.EncryptedStringType, whose source (algorithm, key, encoding) is not in the input. The translation neither encrypts nor decrypts: FindCustomerByEmail compares the parameter with the stored column value and returns Email as stored. If the type really transforms the value, a plain-text argument will probably find no rows, and any returned Email will be the stored ciphertext. The conversion has to be added to match the source.",
    "The email parameter is sent as a non-Unicode string (varchar) to match the VARCHAR(200) column; the parameter type the custom type really uses is unknown.",
    "The filter 'tenant' on ShopOrder is declared in the mapping, but no input code enables it, and NHibernate filters are off by default. FindOrdersSince therefore returns the orders of all companies. If the application enables the filter on the session elsewhere, a condition on CompanyId is missing here, and the source method has no parameter for it.",
    "The source is assumed to run with an NHibernate dialect for SQL Server 2008 or later and without the setting that keeps the old datetime type, so 'since' is sent as datetime2 with its fractional seconds.",
    "Decimal parameters are sent with precision 28 and scale 5, which I recall, without having checked it, as the defaults of NHibernate's SQL Server driver. This matters only for arguments with more than five decimal places.",
    "No source query with a visible text has an ordering, so the translated queries have no ORDER BY and the order of the rows is not guaranteed.",
    "The 'virtual' modifiers, needed only for NHibernate proxies, were dropped; the Equals and GetHashCode overrides of ShopOrder and ShopOrderLine were kept.",
    "Non-nullable string properties are initialised with 'null!' to compile without nullable warnings; the columns are NOT NULL.",
    "Each query class is named after its method with the suffix 'Query', because a C# class cannot contain a method with the class's own name.",
    "The code was neither compiled nor run."
  ]
}
```