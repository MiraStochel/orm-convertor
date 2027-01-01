FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    // The source mapping declares the filter "tenant" (CompanyId = :companyId) on ShopOrder. The input shows
    // neither where the filter is enabled nor its value, so this query does NOT restrict the rows to one
    // company. Where the application enables the filter, add: AND o.[CompanyId] = @companyId
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // datetime2 keeps the full precision of the value; datetime would round it to 1/300 s.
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

    // The source maps Email with Shop.Infrastructure.EncryptedStringType, whose code is not part of the
    // input: this query compares and returns the stored column value without any conversion. The type's
    // conversion has to be applied to the parameter and to the Email of every returned row.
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
    // The text of the named query "ShopProduct.Clearance" is not part of the input. This condition is a
    // guess from its name and parameter, and it is known not to return the rows of the source query:
    // replace it with the condition of the real named query.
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
  "model": "Claude (made by Anthropic; the exact version is not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "RESULT: this translation is incomplete. In the check tool all files compiled and ran; FindOrderLines, FindCustomerNames and FindProductsAbovePrice returned the rows of the source, while FindOrdersSince, FindCustomerByEmail and FindClearanceProducts returned OTHER rows than the source. Each of these three depends on something the input refers to but does not contain. After the last check only comments and this report were changed, apart from going back to the FindOrdersSince and FindClearanceProducts variants of the first check.",
    "FindOrdersSince: the mapping declares the filter 'tenant' (CompanyId = :companyId) on ShopOrder, but the input shows neither code that enables it nor a value for companyId, and the source method has no such parameter. The query is therefore not restricted to a company and can return orders of other tenants. The mismatch in the check is probably caused by the filter being enabled in the source session; this is an inference. To complete it, supply the company id and add AND o.[CompanyId] = @companyId. No company id was hard-coded.",
    "FindCustomerByEmail: Email is mapped with Shop.Infrastructure.EncryptedStringType, whose code (algorithm, key, encoding) is not in the input. The query compares the parameter with the stored value and returns the stored value, both without conversion. To complete it, apply the conversion of that type to the parameter and to Email in the returned rows.",
    "FindClearanceProducts: the named query 'ShopProduct.Clearance' is not defined in any input file. The condition IsDiscontinued = 1 AND UnitPrice <= @maxPrice is a guess from the name and the parameter. The check showed that neither this condition nor the variant with < returns the rows of the source. To complete it, the text of the named query is needed.",
    "The parameter since is sent as datetime2, as I expect NHibernate 5 to do for SQL Server 2008 and later, so that it is not rounded to the precision of datetime. A variant that sent datetime also differed from the source in the check.",
    "The parameter email is sent as varchar, the type of the column.",
    "The source queries have no ORDER BY, so none was added and the order of the rows is not defined.",
    "The modifier virtual was dropped from the entity properties because Dapper creates no proxies; the non-nullable string properties are initialized with null! to suit nullable reference types. Equals and GetHashCode were kept."
  ]
}
```