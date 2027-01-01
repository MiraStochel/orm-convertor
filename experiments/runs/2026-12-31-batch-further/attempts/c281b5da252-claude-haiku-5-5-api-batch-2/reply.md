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
        => connection.Query<ShopOrder>(Sql, new { since }).ToList();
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // The source maps Email with the custom type Shop.Infrastructure.EncryptedStringType,
    // which is not part of the input. This query compares the stored column value as it is.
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
    // The source fails with a missing named query, so this translation fails the same way.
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
    "Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose source is not in the input. NHibernate would encrypt the parameter and decrypt the column, so FindCustomerByEmail and the Email values cannot match the source if the column holds encrypted data. The translation compares and returns the stored value as it is.",
    "The named query ShopProduct.Clearance is not defined in the given mapping. The source therefore fails when GetNamedQuery is called. FindClearanceProducts throws NotSupportedException and returns no rows. If a mapping file outside the input defines the query, its SQL is unknown and the method must be written again.",
    "The filter 'tenant' is defined but never enabled by the source, so no CompanyId filter is applied in FindOrdersSince or FindOrderLines.",
    "The source queries have no ORDER BY. The translation orders each result by its primary key (or LineNumber within one order) to make the row order deterministic; the set of rows is unchanged.",
    "Entity classes are plain classes with getters and setters. The virtual modifiers, the Equals and GetHashCode overrides and the NHibernate mapping details are dropped. Non-nullable string properties are initialized to string.Empty to avoid nullable warnings.",
    "Parameters are passed as the .NET values in an anonymous object. DateTime is sent as DbType.DateTime, as NHibernate sends it. decimal values are sent by value without explicit precision and scale; NHibernate's default decimal(19,5) could round a value with more than five decimal places, which the input does not exercise.",
    "The string parameter email is sent as NVARCHAR against a VARCHAR(200) column. SQL Server converts the column to NVARCHAR for the comparison, so the rows match, but the index on the column is not used for an equality seek.",
    "The entity file ShopOrder.cs carries using System; because the caller supplies only the implicit usings of the query shape. The query files rely on the implicit usings System, System.Collections.Generic and System.Linq for DateTime, List<T> and ToList().",
    "Each query class is named after its method with the suffix Query, because a class cannot share the name of its method.",
    "The SQL text uses the placeholder {{schema}} for every table, and the column names of the SELECT lists are the property names, so Dapper maps them without aliases."
  ]
}
```