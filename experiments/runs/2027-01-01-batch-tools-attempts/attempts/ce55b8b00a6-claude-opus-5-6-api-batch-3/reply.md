FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // UNRESOLVED: the source maps this column through Shop.Infrastructure.EncryptedStringType,
    // whose code is not part of the input. This property holds the value exactly as it is stored
    // in the column, not the value the source returns.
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
    // UNRESOLVED: the mapping defines the filter "tenant" (CompanyId = :companyId) on ShopOrder.
    // The source most likely runs with that filter enabled, but the input contains neither the
    // call that enables it nor the company id. This query therefore returns the orders of ALL
    // companies. Once the id is known, add: AND o.[CompanyId] = @companyId
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Dapper would send a DateTime as datetime, which rounds to 1/300 second;
        // the column is datetime2(3), so the parameter is sent as datetime2.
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

    // UNRESOLVED: the source maps Email through Shop.Infrastructure.EncryptedStringType, whose
    // algorithm and key are not part of the input. No conversion is done here: email is compared
    // with the stored value, and the stored value is returned. To match the source, apply the
    // type's write conversion to the parameter below and its read conversion to Email of each row.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        // The column is varchar, so the parameter is sent as varchar.
        var parameters = new DynamicParameters();
        parameters.Add("email", email, DbType.AnsiString);

        return connection.Query<ShopCustomer>(Sql, parameters).ToList();
    }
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
    // This condition is a GUESS from the query name, the parameter name and the columns. An
    // earlier guess with <= instead of < returned other rows than the source.
    // Replace the condition with the one of the original named query.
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
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied with the conversation about how to state time estimates; it has no bearing on this task and was not used."
  ],
  "assumptions": [
    "SUMMARY: the three queries the check reported as different (FindOrdersSince, FindCustomerByEmail, FindClearanceProducts) each depend on something the input does not contain, so none of them can be corrected reliably from it. FindOrdersSince and FindCustomerByEmail run the same SQL as before and must be expected to differ again; FindClearanceProducts has a new, unverified guess. Do not rely on these three until the missing pieces are supplied.",
    "UNRESOLVED - FindOrdersSince: the most likely cause of the difference is the mapped filter 'tenant' (CompanyId = :companyId) on ShopOrder, enabled by session code outside the input. The company id is nowhere in the input, and the prescribed signature has no parameter for it. I did not invent an id, so the query returns the orders of all companies, which may expose rows of other tenants. Needed: the value or source of companyId; then add AND o.[CompanyId] = @companyId.",
    "UNRESOLVED - FindCustomerByEmail and ShopCustomer.Email: the mapping uses Shop.Infrastructure.EncryptedStringType, whose code, algorithm and key are not in the input. I did not invent a conversion: the parameter is compared with the stored value and the stored value is returned. Needed: the code of the type and its key; then its write conversion must be applied to the parameter and its read conversion to Email of each returned row.",
    "UNRESOLVED - FindClearanceProducts: the definition of the named query 'ShopProduct.Clearance' is not in the input. The earlier guess (IsDiscontinued = 1 AND UnitPrice <= @maxPrice) was refuted by the check. It is replaced by another guess, IsDiscontinued = 1 AND UnitPrice < @maxPrice, chosen because FindProductsAbovePrice also compares strictly. Other conditions are equally possible, such as no condition on IsDiscontinued, IsDiscontinued = 0, or an ordering. Needed: the text of the named query.",
    "The email parameter is sent as varchar (DbType.AnsiString) because the column is VARCHAR(200); the parameter type used by EncryptedStringType is unknown.",
    "The since parameter is sent as datetime2 (DbType.DateTime2), on the assumption that the source runs with a SQL Server 2008 or later dialect and without sql_types.keep_datetime. If the source sends datetime instead, rows at the boundary could differ; I consider this a less likely cause of the reported difference than the tenant filter.",
    "No query text visible in the input has an ORDER BY, so none was added; the order of the returned rows is not defined, as in the source.",
    "The virtual modifiers were dropped because they served only NHibernate proxies. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine were kept to preserve the equality of the classes.",
    "String properties are initialised with string.Empty only to satisfy nullable reference types; all the columns are NOT NULL.",
    "The static class of each query file is named after its method with the suffix 'Query', because a class cannot contain a method of its own name."
  ]
}
```