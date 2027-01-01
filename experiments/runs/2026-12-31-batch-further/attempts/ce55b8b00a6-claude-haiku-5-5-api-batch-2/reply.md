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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = @"
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice]
FROM [{{schema}}].[ShopOrderLines]
WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
ORDER BY [LineNumber];";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
}
```
FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // The source maps Email with the custom type Shop.Infrastructure.EncryptedStringType,
    // which is not part of the input. NHibernate encrypts the parameter and decrypts the column
    // through that type. Dapper cannot apply it, and the rows cannot be compared without it,
    // so this translation does not run a query that would return other rows silently.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => throw new NotSupportedException(
            "Email uses the custom type Shop.Infrastructure.EncryptedStringType, which is not in the input; this query cannot be translated faithfully.");
}
```
FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
using Dapper;
using System.Data;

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

namespace Shop;

public static class FindClearanceProductsQuery
{
    // The source runs the named query "ShopProduct.Clearance", which is not defined in the input.
    // The source fails with a missing named query, so this translation fails as well.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => throw new NotSupportedException("Named query 'ShopProduct.Clearance' is not defined in the input.");
}
```
REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindOrdersSince: NHibernate sends a DateTime parameter as DbType.DateTime, which rounds to 1/300 second and is compared with the DATETIME2(3) column after that rounding. Dapper's default would send DateTime2 without that rounding, so the parameter is now added to DynamicParameters with DbType.DateTime to match the source. The ORDER BY by primary key is kept to make the row order deterministic; the source has no ORDER BY.",
    "FindCustomerByEmail: Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose source is not in the input. NHibernate encrypts the parameter and decrypts the column through that type; the algorithm and key are unknown. A plain comparison of the stored column returns other rows than the source, so the method now throws NotSupportedException instead of returning rows that differ silently. The method must be written again once the type is available.",
    "The named query ShopProduct.Clearance is not defined in the given mapping, so the source fails when GetNamedQuery is called. FindClearanceProducts throws NotSupportedException and returns no rows. If a mapping outside the input defines the query, its SQL is unknown and the method must be written again.",
    "The filter 'tenant' is defined but never enabled by the source, so no CompanyId filter is applied in FindOrdersSince or FindOrderLines.",
    "Entity classes are plain classes with getters and setters. The virtual modifiers, the Equals and GetHashCode overrides and the NHibernate mapping details are dropped. Non-nullable string properties are initialized to string.Empty to avoid nullable warnings.",
    "FindOrderLines, FindCustomerNames and FindProductsAbovePrice were reported as agreeing with the source and are unchanged apart from the reprinting. Decimal parameters are passed by value through the anonymous object.",
    "The source queries have no ORDER BY. The translation orders each result by its primary key (or LineNumber within one order) to make the row order deterministic; the set of rows is unchanged.",
    "The query files rely on the implicit usings System, System.Collections.Generic and System.Linq for DateTime, List<T>, NotSupportedException and ToList(). The entity file ShopOrder.cs carries using System; for DateTime.",
    "Each query class is named after its method with the suffix Query, because a class cannot share the name of its method.",
    "The SQL text uses the placeholder {{schema}} for every table, and the column names of the SELECT lists are the property names, so Dapper maps them without aliases."
  ]
}
```