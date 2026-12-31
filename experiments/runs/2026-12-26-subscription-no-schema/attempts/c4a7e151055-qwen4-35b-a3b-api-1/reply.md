FILE: Shop.cs | CSharpEntity

```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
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

    public override bool Equals(object? obj)
        => obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}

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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
FROM {{schema}}.ShopOrders
WHERE PlacedAt >= @since";

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice
FROM {{schema}}.ShopOrderLines
WHERE CompanyId = @companyId AND OrderId = @orderId";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = @"
SELECT CustomerId, Name, Email
FROM {{schema}}.ShopCustomers
WHERE Email = @email";

        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = @"
SELECT CustomerId, Name
FROM {{schema}}.ShopCustomers";

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = @"
SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
FROM {{schema}}.ShopProducts
WHERE UnitPrice > @minPrice";

        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = @"
SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
FROM {{schema}}.ShopProducts
WHERE IsDiscontinued = 1 AND UnitPrice <= @maxPrice";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (claude-opus-4-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query \"ShopProduct.Clearance\" is not defined in the supplied mapping file, so its body was invented. It is read as clearance stock: discontinued products priced at or below the given ceiling - \"IsDiscontinued = 1 AND UnitPrice <= @maxPrice\" (bit compared with 1, upper bound inclusive, mirroring the strict \">\" of FindProductsAbovePrice).",
    "ShopCustomer.Email is declared with the custom NHibernate type Shop.Infrastructure.EncryptedStringType. No decryption infrastructure is available to Dapper code, and no type handler may be registered, so the column is read as a plain string; this assumes the value returned by the column is the value the source method yields (i.e. the encryption layer is out of scope of the translation).",
    "Each query selects exactly the columns mapped for its entity, in the order the mapping declares them; Dapper matches them by name (DefaultTypeMap.MatchNamesWithUnderscores stays false), so no column aliases are needed.",
    "HQL comparison operators were kept literally: \">=\" for FindOrdersSince, \"=\" for FindOrderLines and FindCustomerByEmail, \">\" for FindProductsAbovePrice.",
    "The \"tenant\" filter (CompanyId = :companyId) is a Hibernate filter that no translated method enables, so it is not applied anywhere.",
    "FindCustomerNames returns the projection as List<dynamic> with columns CustomerId and Name, obtained with Dapper's dynamic (DapperRow) query.",
    "Entity properties are plain auto-properties with getters and setters (the \"virtual\" modifiers and the NHibernate mapping metadata are dropped); the Equals/GetHashCode overrides of ShopOrder and ShopOrderLine are kept, and non-nullable string properties get a null-forgiving initializer so the build stays warning-free under nullable reference types.",
    "Parameter names in the SQL are the source parameter names prefixed with @; Dapper binds them by name, and {{schema}} is left verbatim in every table reference so the caller can substitute the real schema.",
    "The connection's own driver defaults (MDY date format, UTC, READ COMMITTED) are relied upon for DateTime handling; no session, transaction, timeout or type-handler configuration is added."
  ]
}
```