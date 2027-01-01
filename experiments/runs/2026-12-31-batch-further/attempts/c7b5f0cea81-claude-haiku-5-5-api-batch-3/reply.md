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
        var parameters = new { email = new DbString { Value = email, IsAnsi = true, IsFixedLength = false, Length = 200 } };
        return connection.Query<ShopCustomer>(sql, parameters).ToList();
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
        const string sql = "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] FROM [{{schema}}].[ShopProducts] WHERE [UnitPrice] <= @maxPrice";
        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain public classes with get/set properties named after the columns; the source's virtual modifiers and its Equals/GetHashCode overrides were dropped, since Dapper does not use them and the entities are to be plain.",
    "One entity file per source class (ShopCustomer, ShopProduct, ShopOrder, ShopOrderLine); one query file per source query (six queries), each with one public static query class named <Method>Query.",
    "The NHibernate custom type Shop.Infrastructure.EncryptedStringType on ShopCustomer.Email is not available to this translation. Email is mapped as a plain string and compared as plain text. If the stored values are encrypted, FindCustomerByEmail and the Email values returned will differ from the source; this cannot be reproduced without the type's code.",
    "FindCustomerByEmail passes the email as a DbString with IsAnsi = true and Length = 200, because the Email column is VARCHAR(200); the other string parameters use the default NVARCHAR, as NHibernate's String type does.",
    "The source enables no filter: the 'tenant' filter in the mapping is defined but never enabled, so no CompanyId filter is added to any query.",
    "The source calls GetNamedQuery(\"ShopProduct.Clearance\"), but no such named query is defined in the input (the mapping has no query element). The source would therefore fail at runtime. The translation guesses the predicate UnitPrice <= @maxPrice with no further condition; this guess must be checked against the real definition.",
    "DateTime and decimal parameters are passed as .NET types (SqlDbType DateTime and Decimal), as NHibernate does for its DateTime and Decimal types.",
    "No ORDER BY is added, because the HQL has none; the row order of the results is therefore unspecified, as in the source.",
    "The schema placeholder {{schema}} is written in every SQL text as [{{schema}}].[TableName]; no schema is written into the C# code otherwise.",
    "Column names in the SELECT lists equal the property names, so Dapper's default name mapping fills every property; the query for FindCustomerNames returns dynamic rows with CustomerId and Name.",
    "The Dapper query methods use Query<T>(sql, parameters).ToList(), and the connection is used as given, with no transaction, timeout or settings change.",
    "The Shop.hbm.xml element for the Email type refers to the assembly Shop.Infrastructure, which is not part of the input; nothing in the translation depends on it beyond the note above."
  ]
}
```