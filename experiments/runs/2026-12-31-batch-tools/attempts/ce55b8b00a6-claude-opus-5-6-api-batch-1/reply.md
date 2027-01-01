FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // UNRESOLVED: the source maps this column through Shop.Infrastructure.EncryptedStringType,
    // which is not part of the input. This property holds the value as it is stored in the
    // column, not the decrypted value the source returns.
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
    // UNRESOLVED: this query returns the orders of EVERY company. The mapping declares a "tenant"
    // filter on ShopOrder (CompanyId = :companyId). The input never enables it, but the check
    // found that the source returns other rows, so the application most likely enables it where
    // it opens its session. The company id it sets there is not part of the input.
    // Once it is known, add: AND o.[CompanyId] = @companyId
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2: the default would be datetime, which rounds to 1/300 of a second.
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
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[Email]
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.[Email] = @email
        """;

    // UNRESOLVED: the source converts both the parameter and the column through
    // Shop.Infrastructure.EncryptedStringType, which is not part of the input. Here the parameter
    // is compared with the stored value as it is, and Email is returned as it is stored. The
    // check found that these are not the rows of the source. To complete this method, encrypt
    // the parameter before the query and decrypt Email after it, exactly as that type does.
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
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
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
    // This predicate is a guess. The check refuted an earlier guess that used <= instead of <;
    // this one is unconfirmed. Replace it with the predicate of the real named query before
    // relying on it.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] < @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it has no bearing on this task and was not used."
  ],
  "assumptions": [
    "STATUS: the three queries the check found to differ (FindOrdersSince, FindCustomerByEmail, FindClearanceProducts) are not confirmed as corrected. Each depends on something that is not in the input. The SQL of FindOrdersSince and FindCustomerByEmail is unchanged and is expected to differ again; FindClearanceProducts has a new guess.",
    "UNRESOLVED - FindOrdersSince: the mapping declares the filter 'tenant' (CompanyId = :companyId) on ShopOrder, and no input file enables it. The check found other rows than the source returns, so the most likely cause is that the application enables the filter where it opens its session. The company id used there is unknown, and the prescribed method signature has no parameter for it. No value was invented: the query still returns the orders of ALL companies and must not be used where tenants have to be separated. Needed: the value or its origin; then add 'AND o.[CompanyId] = @companyId'.",
    "UNRESOLVED - ShopCustomer.Email and FindCustomerByEmail: the mapping uses the custom type Shop.Infrastructure.EncryptedStringType, whose source is not in the input. Its algorithm, key and encoding are unknown, and none was invented. The parameter is compared with the stored value and Email is returned as stored; the check showed that this does not give the rows of the source. Needed: the source of that type and its key; then convert the parameter before the query and Email after it.",
    "UNRESOLVED - FindClearanceProducts: the definition of the named query 'ShopProduct.Clearance' is in none of the input files. The check refuted the first guess, 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice'. This answer uses 'IsDiscontinued = 1 AND UnitPrice < @maxPrice', which is another guess from the names and not derived from the input. The real query may have other conditions or an ORDER BY. Needed: the original definition.",
    "The email parameter is sent as an ANSI string (varchar), because the column is VARCHAR(200). The parameter type that EncryptedStringType uses is unknown.",
    "The parameter since is sent as datetime2, on the assumption that NHibernate 5.7.0 runs with a SQL Server 2008 or later dialect and driver and without the sql_types.keep_datetime setting. If the source sends datetime instead, rounding of the parameter could also change the rows of FindOrdersSince; this is considered less likely than the tenant filter.",
    "None of the source queries whose text is given has an ORDER BY, so the translated queries have none, and the order of their rows is not defined.",
    "The virtual modifiers were dropped because only NHibernate proxies need them. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine were kept.",
    "Non-nullable string properties are initialized with null! only to avoid nullable warnings; their columns are NOT NULL.",
    "The mapping file Shop.hbm.xml has no Dapper counterpart. Its table and column names are carried by the SQL texts and the property names, which are equal to the column names.",
    "I did not compile or run this version of the code."
  ]
}
```