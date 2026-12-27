FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Holds the value exactly as stored in the column. The NHibernate mapping passed it through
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
    // The mapping declares a filter "tenant" (CompanyId = :companyId) on ShopOrder. The input never
    // enables it, so no tenant condition is applied here.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Sent explicitly as datetime2: a plain DateTime would go out as datetime, which is rounded
        // to 1/300 second and would shift the boundary against the DATETIME2(3) column.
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
    // WARNING: the NHibernate mapping converts Email with Shop.Infrastructure.EncryptedStringType,
    // which is not part of the input. This query compares and returns the raw column value: if the
    // column holds ciphertext, the parameter must be encrypted and the result decrypted.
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
        // decimal(28,5) is the parameter type assumed for NHibernate's SQL Server driver when the
        // mapping gives no precision and scale; see the report.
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
    // WARNING: the text of the named query "ShopProduct.Clearance" is not part of the input.
    // The WHERE clause below is a guess from the names of the query and its parameter; replace it
    // with the condition of the real named query before relying on the result.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        // Same parameter type as in FindProductsAbovePrice; see the report.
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
    "System prompt of the interface (Claude Agent SDK): general instructions, including one on time estimates; not used for the translation",
    "Environment details supplied by the interface: working directory, platform, shell, OS version, model name, current date; apart from the model name, which this report states, not used",
    "User's email address supplied automatically by the interface; not used"
  ],
  "assumptions": [
    "FindClearanceProducts: the named query 'ShopProduct.Clearance' is called in ProductRepository.cs, but its definition is missing from the input (Shop.hbm.xml contains no query or sql-query element). Its text could not be translated. The condition 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice' is a guess from the names of the query and the parameter. If the real query differs (for example '<' instead of '<=', no condition or the opposite condition on IsDiscontinued, further conditions, an ordering or a row limit), this method returns too many, too few or other products, without any error. The real definition must be put in before the method is used.",
    "FindCustomerByEmail: the mapping reads and writes ShopCustomer.Email through the custom type Shop.Infrastructure.EncryptedStringType, whose code and key are missing from the input. The translation assumes no conversion: it compares the raw column with the plain parameter, sent as varchar, and returns the raw column value. If the type encrypts, as its name says, the source query encrypts the parameter and decrypts the result, while this method would normally find no row for a plaintext email, and any row it does return would carry ciphertext in Email. To be equivalent, the conversion of that type must be applied to the parameter and to the returned Email. FindCustomerNames does not read Email and is not affected.",
    "FindOrdersSince: the mapping declares the filter 'tenant' (CompanyId = :companyId) on ShopOrder, which takes effect only in a session where it is enabled. Nothing in the input calls EnableFilter, and the source method has no companyId parameter, so the translation applies no tenant condition and returns the orders of all companies. If the application enables the filter elsewhere on the session it passes in, the source returns only the orders of one company and this method returns additional rows of other tenants.",
    "FindOrdersSince: the NHibernate configuration (dialect, driver, sql_types.keep_datetime) is not in the input. The translation assumes a dialect for SQL Server 2008 or later with default settings, for which NHibernate sends a DateTime parameter as datetime2 with its full fraction of a second, and it therefore sends datetime2 too. If the source sends datetime instead, its value is rounded to 1/300 second, and orders placed within a few milliseconds of 'since' could be included in one result and missing from the other.",
    "FindProductsAbovePrice, FindClearanceProducts: assumed that the SQL Server driver of NHibernate 5.7.0 sends a decimal parameter without mapped precision and scale as decimal(28,5); the translation sets the same precision and scale. For values with at most five decimal places and at most 23 integer digits this makes no difference. If the assumption does not hold, a price parameter with more than five decimal places is adjusted to five here but not in the source, so a product whose UnitPrice lies directly at that boundary could be included in one result and missing from the other."
  ]
}
```