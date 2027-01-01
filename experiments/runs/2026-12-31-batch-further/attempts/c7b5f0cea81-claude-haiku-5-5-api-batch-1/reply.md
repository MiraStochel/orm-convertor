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
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: FindOrdersSinceQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersSinceQuery
{
    private const string Sql = @"
SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [PlacedAt] >= @since";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(Sql, parameters).ToList();
    }
}
```

FILE: FindOrderLinesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = @"
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice]
FROM [{{schema}}].[ShopOrderLines]
WHERE [CompanyId] = @companyId AND [OrderId] = @orderId";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId = companyId, orderId = orderId }).ToList();
}
```

FILE: FindCustomerByEmailQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    private const string Sql = @"
SELECT [CustomerId], [Name], [Email]
FROM [{{schema}}].[ShopCustomers]
WHERE [Email] = @email";

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        var emailParam = new DbString { Value = email, IsAnsi = true, IsFixedLength = false, Length = 200 };
        return connection.Query<ShopCustomer>(Sql, new { email = emailParam }).ToList();
    }
}
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql = @"
SELECT [CustomerId], [Name]
FROM [{{schema}}].[ShopCustomers]";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query(Sql).ToList();
}
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [UnitPrice] > @minPrice";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice = minPrice }).ToList();
}
```

FILE: FindClearanceProductsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindClearanceProductsQuery
{
    private const string Sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 1 AND [UnitPrice] <= @maxPrice";

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice = maxPrice }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query ShopProduct.Clearance is not in the input. I assumed it selects discontinued products priced at or below maxPrice (IsDiscontinued = 1 AND UnitPrice <= maxPrice). If the real definition differs, FindClearanceProducts returns different rows.",
    "The Email property of ShopCustomer uses the custom type Shop.Infrastructure.EncryptedStringType, whose source is not in the input. The translation reads and compares Email as plain text. If the column holds encrypted values, FindCustomerByEmail and the Email values will not match the source; this cannot be reproduced from the input.",
    "The NHibernate filter 'tenant' (CompanyId = :companyId) is defined in the mapping but never enabled by the input code, so no CompanyId restriction is applied to ShopOrders in FindOrdersSince.",
    "FindOrdersSince sends the since value as a DateTime2 parameter (DbType.DateTime2) so that it compares at the precision of the DATETIME2(3) column without rounding to datetime. I assumed this matches what NHibernate sends; if NHibernate sends datetime, rows at millisecond boundaries could differ.",
    "FindOrdersSince uses DynamicParameters instead of an anonymous object, because an anonymous object cannot set the DbType. The other queries use anonymous objects.",
    "FindCustomerByEmail sends email as a non-Unicode DbString (IsAnsi true, Length 200) because the Email column is VARCHAR(200), following the Dapper documentation excerpt on ANSI strings.",
    "No ORDER BY is added to any query, because the HQL has none. The row order of the Dapper results is therefore unspecified, and the caller's comparison is assumed to be order-insensitive or to rely on the same server plan.",
    "Shop.hbm.xml is not translated into a file. The schema and table names are written into the SQL texts as [{{schema}}].[Table], and the column names are the ones the mapping gives. No Dapper.Contrib or other annotations are used, because only the Dapper package is allowed.",
    "The NHibernate Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are dropped, because the entity classes are to be plain classes; the rows are compared by value.",
    "The virtual modifiers are dropped. The string properties are initialised to string.Empty so that the nullable-reference-type build produces no warnings; the NOT NULL columns never produce null.",
    "Each query class is named <MethodName>Query, because a class cannot have the same name as one of its own methods, and the file name is the class name with the .cs extension.",
    "Dapper's dynamic rows for FindCustomerNames are returned as List<dynamic> with the columns CustomerId and Name, read through Query(sql), with no parameters.",
    "The entity files carry no using directives, because the only namespace they need, System, is one of the implicit usings supplied by the caller."
  ]
}
```