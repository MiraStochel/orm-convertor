FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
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

FILE: FindOrdersSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.PlacedAt >= @since";

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindOrderLinesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
            SELECT l.CompanyId, l.OrderId, l.LineNumber, l.ProductId, l.Quantity, l.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] AS l
            WHERE l.CompanyId = @companyId AND l.OrderId = @orderId";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = @"
            SELECT c.CustomerId, c.Name, c.Email
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Email = @email";

        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
}
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId, c.Name
            FROM [{{schema}}].[ShopCustomers] AS c";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.UnitPrice > @minPrice";

        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProductsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 1 AND p.UnitPrice <= @maxPrice";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Email property of ShopCustomer is mapped with the custom NHibernate type Shop.Infrastructure.EncryptedStringType, whose code was not supplied. The translation treats Email as a plain string column, reads it raw and compares the email parameter raw. If that type encrypts or otherwise transforms the stored value, FindCustomerByEmail (and the Email values it returns) will not match the source rows. This is the one known point where the translation may differ, and it cannot be fixed without the type's code.",
    "The named query ShopProduct.Clearance used by FindClearanceProducts is not defined in the supplied mapping file. Its HQL is unknown. The translation assumes it selects discontinued products whose UnitPrice is at or below maxPrice (IsDiscontinued = 1 AND UnitPrice <= @maxPrice). This must be checked against the real definition.",
    "The tenant filter defined in Shop.hbm.xml on ShopOrder is not enabled by any supplied source code (no EnableFilter call), so FindOrdersSince and FindOrderLines are translated without any CompanyId restriction beyond their own parameters.",
    "No query in the source has an ORDER BY, so none is added; the order of the returned rows is unspecified in both versions and rows are assumed to be compared without regard to order.",
    "Each query method is named after its source method and its class is named after the method with the suffix Query; each file is named after its class with the extension .cs.",
    "Entity classes keep the names and types of the source properties, lose the virtual modifier, and lose the NHibernate-oriented Equals and GetHashCode overrides, which Dapper does not need. Non-nullable columns map to non-nullable reference properties (string), as in the worked example, so nullable-reference warnings may appear but do not block compilation.",
    "Parameters are passed as the same .NET values as in the source (DateTime, int, decimal, string). Dapper with SqlClient sends string as nvarchar and DateTime as datetime, which I assumed matches NHibernate's parameter types for these comparisons; with the CI collation, string equality is case-insensitive in both.",
    "FindCustomerNames returns dynamic rows whose keys are CustomerId and Name, as the task requires; the source's object[] rows have the same two values in the same order.",
    "Implicit usings System, System.Collections.Generic and System.Linq are not repeated in the query files; the files add only the usings they need beyond those (System where DateTime is used, System.Data and Dapper everywhere).",
    "Table names are written as [{{schema}}].[TableName] in the SQL text, with the placeholder replaced by the real schema before compilation."
  ]
}
```