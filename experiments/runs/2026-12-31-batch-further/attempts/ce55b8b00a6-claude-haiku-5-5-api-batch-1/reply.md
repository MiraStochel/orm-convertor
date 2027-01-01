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

FILE: FindOrdersSince.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersSinceQuery
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
        FROM [{{schema}}].[ShopOrders]
        WHERE [PlacedAt] >= @since
        ORDER BY [CompanyId], [OrderId]
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(Sql, parameters).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice]
        FROM [{{schema}}].[ShopOrderLines]
        WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
        ORDER BY [CompanyId], [OrderId], [LineNumber]
        """;

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // The source maps Email with Shop.Infrastructure.EncryptedStringType, which is not in the input
    // and cannot be reproduced here. The stored value is compared and returned as it is in the table.
    private const string Sql = """
        SELECT [CustomerId], [Name], [Email]
        FROM [{{schema}}].[ShopCustomers]
        WHERE [Email] = @email
        ORDER BY [CustomerId]
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).ToList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql = """
        SELECT [CustomerId], [Name]
        FROM [{{schema}}].[ShopCustomers]
        ORDER BY [CustomerId]
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        WHERE [UnitPrice] > CAST(@minPrice AS decimal(19,5))
        ORDER BY [ProductId]
        """;

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // The named query ShopProduct.Clearance is not defined in any input file. The source method
    // fails at run time with a named-query-not-known error, so this translation fails the same way.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        throw new InvalidOperationException("Named query ShopProduct.Clearance is not defined in the input; the source method fails the same way.");
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Email is mapped with type Shop.Infrastructure.EncryptedStringType, which is not in the input and whose algorithm is unknown. It cannot be reproduced without a Dapper type handler, and the caller registers none. FindCustomerByEmail therefore compares the plain parameter with the stored value and returns the stored value unchanged. Its rows differ from the source wherever Email is stored encrypted; this cannot be corrected from the input.",
    "The source sends a DateTime parameter as datetime2, since NHibernate's SQL Server dialects map DbType.DateTime to DATETIME2. Dapper would send a DateTime as datetime, which rounds the value to 1/300 second, so FindOrdersSince passes the parameter with DbType.DateTime2 through DynamicParameters and compares it to the column without a cast.",
    "The named query ShopProduct.Clearance is not defined in any input file. The source fails at run time, so FindClearanceProducts throws InvalidOperationException and returns no rows, which matches the source's failure.",
    "The filter 'tenant' is defined in the mapping but never enabled in the input. No filter is applied, so FindOrdersSince returns orders of all companies, as the source does.",
    "The HQL queries have no ORDER BY. ORDER BY clauses on the key columns were added for deterministic output. They do not change the set of rows.",
    "FindProductsAbovePrice casts the parameter to decimal(19,5), assuming NHibernate's default Decimal SQL type, since the mapping gives no length or precision. This query agreed with the source in the check and is unchanged.",
    "Entity classes lose the virtual modifier and the Equals and GetHashCode overrides, which only served NHibernate identity handling. String properties are initialized to string.Empty for nullable reference types. Each entity class is in its own file.",
    "Query classes are named after the method with a Query suffix (for example FindOrdersSinceQuery) to avoid clashes with the method names. Each query method has the source method name and parameter names, and takes IDbConnection first.",
    "FindCustomerNames returns List<dynamic> from Query<dynamic>, with the columns CustomerId and Name.",
    "The {{schema}} placeholder is written literally in every table reference, as the rules require.",
    "No tool, search, source or context was used. Only this message was used."
  ]
}
```