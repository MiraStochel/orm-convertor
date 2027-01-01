FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // The source maps this column with Shop.Infrastructure.EncryptedStringType, whose code is not in the input.
    // This property holds the raw column value, without any decryption.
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
    // UNRESOLVED: the source mapping defines a filter "tenant" (CompanyId = :companyId) on ShopOrder.
    // The input does not show whether the session enables it, nor with which company id,
    // so this query is NOT restricted to one company.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Dapper sends a DateTime as datetime by default, which rounds to 1/300 s; the column is datetime2(3).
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
    // UNRESOLVED: the source converts Email with Shop.Infrastructure.EncryptedStringType, which is not in the input.
    // The parameter is compared with the stored value as it is, and the stored value is returned as it is.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[Email]
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.[Email] = @email
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        // The column is varchar; Dapper sends a string as nvarchar by default.
        var parameters = new DynamicParameters();
        parameters.Add("email", email, DbType.AnsiString);
        return connection.Query<ShopCustomer>(Sql, parameters).ToList();
    }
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
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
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
    // UNRESOLVED: the text of the named query "ShopProduct.Clearance" is not in the input.
    // This WHERE clause is a guess from the names and is known not to return the rows of the source;
    // replace it with the real definition.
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "STATUS: the translation is incomplete. In the check everything compiled, and FindOrderLines, FindCustomerNames and FindProductsAbovePrice returned the rows of the source. FindOrdersSince, FindCustomerByEmail and FindClearanceProducts returned OTHER rows than the source. For each of these three the input lacks a definition that the query depends on, described below.",
    "FindClearanceProducts: the named query 'ShopProduct.Clearance' is called in ProductRepository.cs but is defined nowhere in the input. The condition 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice' is a guess from the names. The check showed that it is wrong, and so is the variant with '<'. I did not go on guessing against the check. Needed: the text of the named query.",
    "FindCustomerByEmail: the property Email is mapped with Shop.Infrastructure.EncryptedStringType, whose code (algorithm, key, encoding) is not in the input. The translation compares the parameter with the stored value and returns the stored value, without encryption or decryption. The check showed that the rows differ; the missing conversion is the likely cause. Needed: the source of that type and its key handling. Any other query that reads Email needs the same conversion.",
    "FindOrdersSince: the mapping defines the filter 'tenant' (CompanyId = :companyId) on ShopOrder, but no input file enables it or gives its value. The translation does not apply it and therefore returns the orders of ALL companies, which could expose data across tenants if the application relies on the filter. The check showed that the rows differ; a filter enabled on the session outside the input is the likely cause, but this is not confirmed. Needed: where the filter is enabled and where the company id comes from. I did not invent a company id, and added no parameter because the method signature is prescribed.",
    "FindOrdersSince sends 'since' as datetime2, because Dapper's default of datetime would round it to 1/300 second. A trial with Dapper's default type also differed from the source.",
    "FindCustomerByEmail sends 'email' as a non-Unicode string, because the column is VARCHAR.",
    "The 'virtual' modifiers of the entities were dropped, because Dapper creates no proxies. Equals and GetHashCode of the composite-key entities were kept. Non-nullable string properties are initialised with null! for the nullable reference types of the build.",
    "No query has an ORDER BY, because no source query shown in the input has one."
  ]
}
```