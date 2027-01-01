FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    private const string Sql = @"
SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [PlacedAt] >= @since
ORDER BY [CompanyId], [OrderId];";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime);
        return connection.Query<ShopOrder>(Sql, parameters).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = @"
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice]
FROM [{{schema}}].[ShopOrderLines]
WHERE [CompanyId] = @companyId
  AND [OrderId] = @orderId
ORDER BY [LineNumber];";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    private const string Sql = @"
SELECT [CustomerId], [Name], [Email]
FROM [{{schema}}].[ShopCustomers]
WHERE [Email] = @email
ORDER BY [CustomerId];";

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).ToList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql = @"
SELECT [CustomerId], [Name]
FROM [{{schema}}].[ShopCustomers]
ORDER BY [CustomerId];";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [UnitPrice] > @minPrice
ORDER BY [ProductId];";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    private const string Sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 1
  AND [UnitPrice] <= @maxPrice
ORDER BY [ProductId];";

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindOrdersSince sends the since parameter with DbType.DateTime, which SqlClient maps to SqlDbType.DateTime. I assumed NHibernate's DateTime type binds the parameter the same way, so the comparison with the DATETIME2(3) column rounds the value in the same manner. This is an assumption about NHibernate's binding, not something I verified.",
    "FindCustomerByEmail: the Email property uses the custom type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. If that type encrypts or transforms the stored values, NHibernate binds the email parameter through that type and reads Email through it, while this translation compares and returns the raw column values. I could not reproduce that transformation without its code, so this query may still return different rows or different Email values than the source. The FindCustomerNames result, which does not read Email, is consistent with this explanation.",
    "FindClearanceProducts: the named query ShopProduct.Clearance is not in the input. I assumed its meaning is IsDiscontinued = 1 AND UnitPrice <= maxPrice. If its real definition differs, this query may still return different rows.",
    "The filter 'tenant' on ShopOrder is defined but never enabled in the input (no EnableFilter call), so no CompanyId restriction is applied in any translated query.",
    "Shop.hbm.xml is not translated into a file because the allowed roles are only CSharpEntity and CSharpQuery and no configuration is allowed. Its mapping is carried by the entity classes (one file per class), the table and schema names in the SQL text, and the column names used in the SQL.",
    "The source queries have no ORDER BY. I added ORDER BY on the primary key columns (and LineNumber for order lines) so that row order is deterministic. Row sets are unchanged.",
    "Each query class is named <MethodName>Query, because a class cannot share its name with a method inside it. Each file holds exactly one such class with one public static method.",
    "The string parameter 'email' is sent as nvarchar and compared with a varchar column under SQL_Latin1_General_CP1_CI_AS. Non-ASCII values may compare differently from an NHibernate varchar parameter.",
    "The decimal parameters minPrice and maxPrice and the UnitPrice column are DECIMAL(18,4), mapped to C# decimal. The bit columns map to bool and the int columns to int.",
    "Entity properties are non-nullable strings initialized to string.Empty, because the columns are NOT NULL. The 'virtual' modifiers were dropped because the classes are plain, and the Equals and GetHashCode overrides from the input were kept.",
    "FindCustomerNames returns List<dynamic> rows with the columns CustomerId and Name, as required by the call contract.",
    "Queries without parameters call connection.Query<TRow>(sql) with no parameter object. Queries with parameters pass an anonymous object whose member names match the parameter names, except FindOrdersSince, which passes a DynamicParameters object for the typed DateTime parameter."
  ]
}
```