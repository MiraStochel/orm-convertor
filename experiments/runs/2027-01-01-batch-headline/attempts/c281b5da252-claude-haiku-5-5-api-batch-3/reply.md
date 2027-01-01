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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = "SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled] FROM [{{schema}}].[ShopOrders] WHERE [PlacedAt] >= @since";
        return connection.Query<ShopOrder>(sql, new { since }).ToList();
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
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice] FROM [{{schema}}].[ShopOrderLines] WHERE [CompanyId] = @companyId AND [OrderId] = @orderId";
        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = "SELECT [CustomerId], [Name], [Email] FROM [{{schema}}].[ShopCustomers] WHERE [Email] = @email";
        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = "SELECT [CustomerId], [Name] FROM [{{schema}}].[ShopCustomers]";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] FROM [{{schema}}].[ShopProducts] WHERE [UnitPrice] > @minPrice";
        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] FROM [{{schema}}].[ShopProducts] WHERE [UnitPrice] <= @maxPrice AND [IsDiscontinued] = 1";
        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query ShopProduct.Clearance is referenced by GetNamedQuery but is not defined in any input file. FindClearanceProducts assumes it means products with UnitPrice at or below maxPrice that are discontinued (IsDiscontinued = 1). If the real definition differs, this query must be replaced.",
    "The Email property of ShopCustomer is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose source is not part of the input and cannot be translated. Dapper returns the stored value unchanged and FindCustomerByEmail compares the plain parameter with the stored column. If the column holds encrypted or transformed values, FindCustomerByEmail and the Email values will not match the NHibernate results. The assembly Shop.Infrastructure is not translated.",
    "The filter definition tenant on ShopOrder (CompanyId = :companyId) is never enabled in the input (no EnableFilter call), so no CompanyId predicate is added to FindOrdersSince.",
    "The ShopOrder and ShopOrderLine mappings are composite keys; all columns are selected and mapped by property name, which Dapper matches case-insensitively.",
    "No ORDER BY is added, as the input has none. The row order is not guaranteed to match NHibernate; rows are assumed to be compared as sets.",
    "The DateTime parameter since is sent by Dapper with its default mapping (SqlDbType DateTime), which is assumed to match what NHibernate's DateTime type sends. Comparing a DATETIME2(3) column with a DATETIME parameter can differ at millisecond boundaries.",
    "Decimal parameters minPrice and maxPrice use Dapper's default mapping without explicit precision or scale, so the comparison is exact against DECIMAL(18,4) values.",
    "String parameters are sent as NVARCHAR by default, so comparisons against the VARCHAR(200) Email column convert the column implicitly. Results are assumed equal under the CI_AS collation.",
    "The schema placeholder {{schema}} is written literally in every table reference in the SQL text, and all identifiers are bracketed.",
    "Entity classes drop the virtual keyword and initialize non-nullable string properties to string.Empty to avoid nullable warnings. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept from the input.",
    "Shop.hbm.xml, OrderRepository, CustomerRepository and ProductRepository have no matching role in the answer format. Their content is covered by the entity files and the query files, which take the names of the repository methods."
  ]
}
```