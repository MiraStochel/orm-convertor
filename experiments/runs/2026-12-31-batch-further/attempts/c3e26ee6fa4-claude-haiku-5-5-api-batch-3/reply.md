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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.PlacedAt >= @since
            ORDER BY o.CompanyId, o.OrderId";

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindOrderLinesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
            SELECT l.CompanyId, l.OrderId, l.LineNumber, l.ProductId, l.Quantity, l.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] AS l
            WHERE l.CompanyId = @companyId AND l.OrderId = @orderId
            ORDER BY l.LineNumber";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmailQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId AS CustomerId, c.Name AS Name
            FROM [{{schema}}].[ShopCustomers] AS c
            ORDER BY c.CustomerId";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.UnitPrice > @minPrice
            ORDER BY p.ProductId";

        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProductsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 1 AND p.UnitPrice <= @maxPrice
            ORDER BY p.ProductId";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "UNRESOLVED, BLOCKING: the mapping of ShopCustomer.Email names the custom type Shop.Infrastructure.EncryptedStringType, whose source is not in the input. NHibernate therefore probably stores Email encrypted and encrypts the parameter of FindCustomerByEmail the same way. The translation cannot reproduce this: Dapper runs no custom type, the caller registers no type handler, and the algorithm is unknown. FindCustomerByEmail compares and returns the plain column value. If the stored values are encrypted, this query returns other rows or none, and Email values differ from the NHibernate ones.",
    "UNRESOLVED: the named query ShopProduct.Clearance used by FindClearanceProducts is not in the input (the mapping has no query element). The translation guesses its meaning: discontinued products (IsDiscontinued = 1) with UnitPrice <= @maxPrice, ordered by ProductId. The rows may differ from the real named query; check the guess against its definition.",
    "The filter definition 'tenant' on ShopOrder is never enabled in the source (no EnableFilter call), so FindOrdersSince returns orders of all companies, and the translation applies no CompanyId condition.",
    "The source queries have no ORDER BY, so their row order is unspecified. The translation adds ORDER BY on the primary-key columns (CompanyId, OrderId for orders; LineNumber for order lines; CustomerId and ProductId for the others) to make the order deterministic; this does not change the set of rows.",
    "The entity classes keep only the properties: the NHibernate virtual modifiers, the Equals and GetHashCode overrides and the Serializable attributes are dropped, since Dapper needs none of them. Equality by composite key of NHibernate is not reproduced.",
    "Non-nullable string properties are declared as in the source; with nullable reference types enabled this produces compiler warnings CS8618, not errors.",
    "A DateTime parameter is sent by Microsoft.Data.SqlClient as datetime2, and the NHibernate parameter type may be datetime; the comparison of PlacedAt >= @since is assumed to give the same rows for the test data.",
    "Decimal parameters are sent by SqlClient with the scale of the value; the NHibernate parameter precision and scale may differ. The comparisons are assumed exact for values with at most four decimal places, the scale of the column.",
    "The table names are written as [{{schema}}].[Table] with brackets, so the schema is replaced in a bracketed identifier.",
    "The using directives System.Collections.Generic, System.Linq and System are written in the files as well as supplied by the caller, as the worked example does; the duplicates are harmless."
  ]
}
```