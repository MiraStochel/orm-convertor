FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = "SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled] " +
                           "FROM [{{schema}}].[ShopOrders] " +
                           "WHERE [PlacedAt] >= @since";
        return connection.Query<ShopOrder>(sql, new { since }).ToList();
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
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice] " +
                           "FROM [{{schema}}].[ShopOrderLines] " +
                           "WHERE [CompanyId] = @companyId AND [OrderId] = @orderId";
        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = "SELECT [CustomerId], [Name], [Email] " +
                           "FROM [{{schema}}].[ShopCustomers] " +
                           "WHERE [Email] = @email";
        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = "SELECT [CustomerId], [Name] " +
                           "FROM [{{schema}}].[ShopCustomers]";
        return connection.Query(sql).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] " +
                           "FROM [{{schema}}].[ShopProducts] " +
                           "WHERE [UnitPrice] > @minPrice";
        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] " +
                           "FROM [{{schema}}].[ShopProducts] " +
                           "WHERE [IsDiscontinued] = 1 AND [UnitPrice] <= @maxPrice";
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
    "Schema: every table name in SQL text and in the Table attributes is written as [{{schema}}].[Table]; the placeholder is left for replacement.",
    "Entities: one file per class, namespace Shop, the virtual keyword dropped (it only served NHibernate proxies), string properties initialised to string.Empty for nullable-reference-type cleanliness, Equals/GetHashCode overrides of ShopOrder and ShopOrderLine kept. A TableAttribute (System.ComponentModel.DataAnnotations.Schema) documents the table and schema; Dapper does not use it.",
    "Shop.hbm.xml has no file of its own in the output; its mapping is carried by the entity classes (property names equal column names, so Dapper maps columns by name) and by the SQL texts.",
    "Filter 'tenant' (CompanyId = :companyId) is defined in the mapping but no source method calls EnableFilter, so no CompanyId restriction is applied: FindOrdersSince returns orders of all companies, as the source does.",
    "EncryptedStringType on ShopCustomer.Email: its source is not in the input and its algorithm is unknown. NHibernate would encrypt the parameter of FindCustomerByEmail and decrypt Email on load; the translation cannot do this, so it compares the plain parameter with the stored column value and returns the stored value. This matches the source only if the stored value is the plain email; otherwise FindCustomerByEmail and the Email values will not match. The required signature forbids extra parameters, so this cannot be fixed inside the given signature.",
    "Named query ShopProduct.Clearance is not in the input. Its definition is unknown; assumed to be: discontinued products (IsDiscontinued = 1) whose UnitPrice is at most maxPrice. This is a guess and may differ from the real named query.",
    "The HQL queries have no ORDER BY, so none is added; the row order is whatever SQL Server returns for the same plan. Comparisons that depend on order may need to sort both sides.",
    "Parameter types: string parameters are sent by Dapper as the default string type; decimal as decimal; DateTime as DateTime. NHibernate's exact SQL parameter types (e.g. datetime versus datetime2) may differ in sub-millisecond edge cases of FindOrdersSince.",
    "FindCustomerNames returns List<dynamic> rows built by Dapper from the SELECT columns CustomerId and Name, as required.",
    "Static class names are <MethodName>Query, because the source repository classes are not translated (no repository class is wanted) and one class per file needs a unique name; the methods carry the source method names.",
    "Boolean columns are compared with the literal 1 in SQL (IsDiscontinued = 1) since they are BIT columns.",
    "No tools, sources or external context were used; the translation was written from this message only."
  ]
}
```