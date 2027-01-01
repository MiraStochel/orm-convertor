FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // The source maps this column through Shop.Infrastructure.EncryptedStringType, whose code is
    // not part of the input. This property holds the value exactly as it is stored in the column.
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

    // The source converts both the parameter and the column value with
    // Shop.Infrastructure.EncryptedStringType, which is not part of the input. No conversion is
    // done here: email is compared with the stored value, and the stored value is returned.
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
    // ASSUMPTION: the text of the named query "ShopProduct.Clearance" is not part of the input.
    // This condition is inferred from the query name, the parameter name and the columns;
    // check it against the original named query.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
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
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called by ProductRepository but its definition is not in the input (Shop.hbm.xml contains no query element). Its text is a guess from the names: IsDiscontinued = 1 AND UnitPrice <= @maxPrice. The real query may use another condition, a strict comparison or an ordering; it must be checked against the original definition before the translation is relied on.",
    "UNRESOLVED - ShopCustomer.Email: the mapping uses the custom type Shop.Infrastructure.EncryptedStringType, whose code, algorithm and key are not in the input. The translation does no encryption or decryption: FindCustomerByEmail compares the parameter with the stored column value and returns the stored value in Email. If the type really transforms values, a plain-text email will normally match no row and Email will hold the stored ciphertext; the type's conversion must then be applied to the parameter before the query and to Email after it.",
    "The email parameter is sent as varchar (DbType.AnsiString) because the column is VARCHAR(200); the parameter type used by EncryptedStringType is unknown.",
    "The filter 'tenant' (CompanyId = :companyId) on ShopOrder is defined in the mapping, but NHibernate applies a filter only when the session enables it, and nothing in the input calls EnableFilter. FindOrdersSince therefore returns the orders of all companies and has no companyId parameter. If the application enables the filter elsewhere, the query needs the additional condition CompanyId = @companyId.",
    "The since parameter is sent as datetime2 (DbType.DateTime2), on the assumption that the source runs with a SQL Server 2008 or later dialect and without sql_types.keep_datetime. Dapper's default for DateTime is datetime, whose rounding to 1/300 second could change which rows match at the boundary.",
    "No query of the input visible here has an ORDER BY, so none was added; the order of the returned rows is not defined, as in the source.",
    "The virtual modifiers were dropped because they served only NHibernate proxies. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine were kept to preserve the equality of the classes.",
    "String properties are initialised with string.Empty only to satisfy nullable reference types; all the columns are NOT NULL.",
    "The static class of each query file is named after its method with the suffix 'Query', because a class cannot contain a method of its own name."
  ]
}
```