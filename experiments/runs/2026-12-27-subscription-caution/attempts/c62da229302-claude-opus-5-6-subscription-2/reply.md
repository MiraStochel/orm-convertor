FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Holds the value as stored in the column. The source mapping reads this column through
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
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2: a plain DateTime argument would go out as datetime, which is rounded
        // to 1/300 s and would miss rows at the boundary of the datetime2(3) column.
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

    // INCOMPLETE: the source mapping converts Email through Shop.Infrastructure.EncryptedStringType,
    // whose code is not part of the input. Here the argument is compared with the stored value as it is,
    // and Email is returned as stored. The conversion has to be added in both directions.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).ToList();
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
        SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name]
        FROM [{{schema}}].[ShopCustomers] AS c
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query(Sql).ToList();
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
        // decimal(28,5) is the parameter type NHibernate's SQL Server driver is assumed to send.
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
    // GUESSED: the text of the named query "ShopProduct.Clearance" is not part of the input.
    // Both conditions below are derived from its name and its parameter only and must be
    // checked against the real definition.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        // decimal(28,5) is the parameter type NHibernate's SQL Server driver is assumed to send.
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
    "System instructions of the interface (Claude Agent SDK agent, rules on time estimates and on handling downloaded files); not used for the translation",
    "The user's e-mail address, attached automatically by Claude Code; not used",
    "Environment information supplied by the interface (working directory, operating system, shell, current date, model name); only the model name was used, for this report"
  ],
  "assumptions": [
    "FindClearanceProducts: the named query 'ShopProduct.Clearance' is called by ProductRepository but is defined in no file of the input, so its text is unknown. The translation GUESSES 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice' from the query name and the parameter name. If the real definition has other conditions (for example no test of IsDiscontinued, IsDiscontinued = 0, '<' instead of '<=', a further condition or an ORDER BY), the method returns other rows or another order without any error. The real definition must be supplied before this method is relied on.",
    "FindCustomerByEmail: ShopCustomer.Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose code (algorithm, key, encoding, parameter type) is not in the input, so its conversion could not be translated. The translation assumes that the stored value equals the property value: it compares the argument unchanged with the column and returns the column unchanged. If the type really encrypts, as its name says, a call with a plain-text e-mail will normally find no row where the source finds the customer, and any row that is returned carries the stored ciphertext in Email instead of the decrypted text. The conversion must be added for the parameter and for the returned Email.",
    "FindOrdersSince: ShopOrder carries the NHibernate filter 'tenant' (CompanyId = :companyId). A filter applies only when it is enabled on the session, and nothing in the input enables it, so the translation assumes it is not enabled and returns the orders of all companies. If the application enables it outside the shown code (for example where the session is opened), the source returns only the orders of one company, and the translation returns additional rows of other companies; the condition 'AND o.CompanyId = @companyId' would then be needed, with a parameter the source method does not have.",
    "FindOrdersSince: the NHibernate configuration is not in the input. The translation assumes a dialect for SQL Server 2008 or later with the default setting for date types, under which NHibernate sends the DateTime parameter as datetime2, and sends datetime2 too. If the source runs with an older dialect or with sql_types.keep_datetime enabled, it sends datetime, rounded to 1/300 s, and rows whose PlacedAt lies within a few milliseconds of 'since' could be in one result and not in the other.",
    "FindProductsAbovePrice: assumed that NHibernate's SQL Server driver sends a decimal parameter without mapped precision as decimal(28,5), so that a value with more than five decimal places is rounded to five; the translation declares the same type. If NHibernate 5.7.0 sends the value unrounded, a minPrice with more than five decimal places that rounds up to a stored price (for example 9.999996 against 10.0000) would return that product in the source and not in the translation. Values with up to five decimal places are not affected. The same parameter type is used in FindClearanceProducts."
  ]
}
```