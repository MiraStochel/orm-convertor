FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] o
            WHERE o.PlacedAt >= @since
            """;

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
        const string sql = """
            SELECT l.CompanyId, l.OrderId, l.LineNumber, l.ProductId, l.Quantity, l.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] l
            WHERE l.CompanyId = @companyId AND l.OrderId = @orderId
            """;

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
    // The source maps Email through Shop.Infrastructure.EncryptedStringType, which is not in the input.
    // This query compares the stored column with the value given, unchanged. See the report.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name, c.Email
            FROM [{{schema}}].[ShopCustomers] c
            WHERE c.Email = @email
            """;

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
        const string sql = """
            SELECT c.CustomerId, c.Name
            FROM [{{schema}}].[ShopCustomers] c
            """;

        return connection.Query<dynamic>(sql).ToList();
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
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] p
            WHERE p.UnitPrice > @minPrice
            """;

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
    // The named query ShopProduct.Clearance is not defined in the input.
    // The predicate below is an assumption. See the report.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] p
            WHERE p.UnitPrice <= @maxPrice
            """;

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query ShopProduct.Clearance is not defined in any file of the input. The translation assumes its HQL is from ShopProduct p where p.UnitPrice <= :maxPrice, and FindClearanceProducts uses UnitPrice <= @maxPrice. If the real definition differs, FindClearanceProducts returns different rows and must be corrected.",
    "The Email property of ShopCustomer is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. The translation cannot reproduce its encryption. FindCustomerByEmail compares the Email column with the email argument unchanged, so it returns the same rows only if the stored values equal the plain values. Otherwise it returns no rows or wrong rows. The caller must supply the same encryption for the parameter and the column, or the query must be changed to match. FindCustomerNames does not read Email and is not affected.",
    "The filter tenant (CompanyId = :companyId) is defined in the mapping but no source method enables it. The translation adds no CompanyId condition to FindOrdersSince. It assumes the session of the source has no filter enabled.",
    "The source queries have no ORDER BY, so none is added. The comparison is assumed to be independent of row order.",
    "The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are dropped, and the virtual modifiers too, because the entity classes are to be plain public classes with getters and setters. No query depends on them.",
    "Entity string properties are initialised to string.Empty to satisfy nullable reference types. Dapper overwrites them with the column values.",
    "Table names are written as [{{schema}}].[TableName] in the SQL text, with the bracketed schema placeholder replaced by the caller.",
    "FindCustomerNames returns List<dynamic> rows built by Dapper with the column names CustomerId and Name, as the input's object[] projection specifies.",
    "Parameters are passed as anonymous objects with the source parameter names. Dapper infers the SQL types from the .NET types: DateTime as datetime2, decimal as decimal, string as nvarchar. The Sku column, mapped as AnsiString in NHibernate, is only read and is not compared, so the type difference does not affect any query.",
    "The query classes are named after their methods with a Query suffix, for example FindOrdersSinceQuery. All entity classes are written to one file named Shop.cs.",
    "Each query method runs with the connection it is given and does not open, close or start a transaction."
  ]
}
```