FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Holds the value exactly as stored in the column. The source maps this column through
    // Shop.Infrastructure.EncryptedStringType, whose code was not part of the input.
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
    // The mapping declares a "tenant" filter (CompanyId = :companyId) on this table. The input
    // never enables it, so it is not applied here: rows of all companies are returned.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Dapper would send a DateTime as DATETIME, which rounds to 1/300 second.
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
        WHERE l.[CompanyId] = @companyId
          AND l.[OrderId] = @orderId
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
    // INCOMPLETE: the source converts Email with Shop.Infrastructure.EncryptedStringType, whose code
    // was not part of the input. This query compares and returns the value as stored in the column.
    // If the column holds ciphertext, the parameter has to be encrypted before the query and
    // Email decrypted after it, with the algorithm and key of that type.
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
        // DECIMAL(28,5) is the type NHibernate's SQL Server driver gives a decimal parameter
        // whose mapping states no precision.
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
    // GUESSED: the text of the named query "ShopProduct.Clearance" was not part of the input.
    // The WHERE clause is inferred from the query name, the parameter name and the columns;
    // check it against the real definition before use.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1
          AND p.[UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        var parameters = new DynamicParameters();
        parameters.Add("maxPrice", maxPrice, DbType.Decimal, precision: 28, scale: 5);

        return connection.Query<ShopProduct>(Sql, parameters).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "MISSING INPUT - FindClearanceProducts: the named query 'ShopProduct.Clearance' is defined neither in Shop.hbm.xml nor in any other input file. Its condition is a guess from the query name, the parameter name and the columns: IsDiscontinued = 1 AND UnitPrice <= @maxPrice, with no ordering. The real query may use another condition, a strict comparison or an ORDER BY. It must be checked against the original definition; equal rows are not assured.",
    "MISSING INPUT - ShopCustomer.Email: the column is mapped with Shop.Infrastructure.EncryptedStringType, whose code, algorithm and key are not in the input. The translation does no encryption or decryption: FindCustomerByEmail compares the parameter with the stored column value and returns the stored value. If the type really encrypts, this query finds no row for a plain-text email, and Email would hold ciphertext. The conversion of that type must be added to the parameter and to the result.",
    "TENANT FILTER - ShopOrder declares the filter 'tenant' (CompanyId = :companyId). An NHibernate filter applies only when the session enables it, and no input code calls EnableFilter. FindOrdersSince therefore returns the orders of all companies. If the application enables the filter where it opens the session, the condition CompanyId = @companyId and a companyId parameter are missing here, and rows of other tenants would be returned. The prescribed signature takes only 'since'.",
    "FindOrdersSince sends 'since' as DATETIME2, assuming the source uses an NHibernate dialect and driver for SQL Server 2008 or later. Dapper's default, DATETIME, would round the value to 1/300 second and could change the rows at the boundary.",
    "The decimal parameters are sent as DECIMAL(28,5). From memory, and not verified, this is the default of NHibernate's SQL Server driver when the mapping states no precision. It matters only for arguments with more than five decimal places.",
    "The email parameter is sent as VARCHAR to match the column type; the SQL type that EncryptedStringType uses is unknown.",
    "No source query whose text is given has an ORDER BY, so none was added and the row order is undefined, as in the source.",
    "The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine were kept as in the input, although Dapper does not need them. The 'virtual' modifiers, needed only for NHibernate proxies, were dropped.",
    "The string properties are initialised with string.Empty to satisfy nullable reference types; all their columns are NOT NULL.",
    "Each static class is named after its method with the suffix 'Query', because a C# member cannot have the name of its enclosing type.",
    "The code was neither compiled nor run."
  ]
}
```