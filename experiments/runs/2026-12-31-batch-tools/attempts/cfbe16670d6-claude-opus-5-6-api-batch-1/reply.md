FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // Holds the column value as stored: the source decrypts it with EncryptedStringType, which was not supplied.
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
    // UNRESOLVED: the source maps a filter "tenant" (CompanyId = :companyId) on ShopOrder. The input does not
    // show where it is enabled or with which value, so this query returns the orders of ALL companies.
    // Where the filter is enabled, add: AND o.[CompanyId] = @companyId
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Dapper would send a DateTime as datetime, which rounds to 1/300 s; the column is datetime2(3).
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(Sql, parameters).AsList();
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
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).AsList();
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
    // UNRESOLVED: the source maps Email with Shop.Infrastructure.EncryptedStringType, which was not supplied.
    // It converts the parameter before the comparison and the column value after the read; neither
    // conversion is done here, so the parameter is compared with the stored value as it is.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[Email]
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.[Email] = @email
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email = new DbString { Value = email, IsAnsi = true } }).AsList();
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
        => connection.Query(Sql).AsList();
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
        => connection.Query<ShopProduct>(Sql, new { minPrice }).AsList();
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
    // UNRESOLVED: the text of the named query "ShopProduct.Clearance" was not supplied. The condition below is
    // a guess from its name and its parameter, and it is known not to return the rows of the source query.
    // Replace it with the condition of the real named query.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).AsList();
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
    "STATUS: the translation is incomplete because the input lacks three definitions. In the check, all files compiled and FindOrderLines, FindCustomerNames and FindProductsAbovePrice returned the rows of the source; FindOrdersSince, FindCustomerByEmail and FindClearanceProducts returned other rows. These three must not be used before the points below are resolved.",
    "FindOrdersSince (differs): the mapping declares the filter 'tenant' (CompanyId = :companyId) on ShopOrder, but the input does not show where it is enabled or with which value. The likely cause of the difference is that the source session has it enabled. No tenant value was invented or hard-coded, and the prescribed signature has no parameter for it, so the query returns the orders of all companies, which can expose one tenant's orders to another. Needed: the code that enables the filter and the source of companyId; then add AND o.[CompanyId] = @companyId.",
    "FindCustomerByEmail (differs): Email is mapped with Shop.Infrastructure.EncryptedStringType, whose code was not supplied. Its algorithm, key and encoding are unknown, so the parameter is not encrypted and the Email read is not decrypted; the query compares and returns the stored value as it is. Needed: the code of that type and its key handling.",
    "FindClearanceProducts (differs): the named query 'ShopProduct.Clearance' is called in ProductRepository but defined in no input file. The condition IsDiscontinued = 1 AND UnitPrice <= @maxPrice is a guess. The variant with < instead of <= was also checked and also differs. No further variants were tried, since matching the test data would not establish the real definition. Needed: the text of the named query.",
    "FindOrdersSince sends 'since' as DbType.DateTime2, because Dapper's default datetime rounds to 1/300 second while the column is datetime2(3). The variant with the default type was also checked and also differs, so the parameter type alone does not explain the difference.",
    "The email parameter is sent as an ANSI string because the column is VARCHAR; the parameter type the missing EncryptedStringType uses is unknown.",
    "The entity properties are no longer virtual, since Dapper creates no proxies; the Equals and GetHashCode overrides of the source are kept. Non-nullable string properties are initialised with null! only to satisfy the nullable analysis.",
    "The source queries have no ORDER BY, so none was added and the row order is not defined."
  ]
}
```