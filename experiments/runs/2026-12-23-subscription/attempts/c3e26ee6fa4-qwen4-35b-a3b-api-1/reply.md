FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
            SELECT *
            FROM {{schema}}.ShopOrders AS o
            WHERE o.PlacedAt >= @since";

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
            SELECT *
            FROM {{schema}}.ShopOrderLines AS l
            WHERE l.CompanyId = @companyId AND l.OrderId = @orderId";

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
            SELECT *
            FROM {{schema}}.ShopCustomers AS c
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
            FROM {{schema}}.ShopCustomers AS c";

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
            SELECT *
            FROM {{schema}}.ShopProducts AS p
            WHERE p.UnitPrice > @minPrice";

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
            SELECT *
            FROM {{schema}}.ShopProducts AS p
            WHERE p.UnitPrice <= @maxPrice AND p.IsDiscontinued = 1";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query 'ShopProduct.Clearance' referenced by ProductRepository.FindClearanceProducts is not defined in the input (there is no <sql-query> in Shop.hbm.xml and no <query> element on the ShopProduct class), so its text had to be invented. It was read as the cheapest reading of the method name and its single parameter: discontinued (clearance) products whose unit price does not exceed :maxPrice, i.e. 'WHERE p.UnitPrice <= @maxPrice AND p.IsDiscontinued = 1'. This is a guess and is the part of the translation most likely to differ from the original rows.",
    "The custom type Shop.Infrastructure.EncryptedStringType is not available in the translation project (only Dapper is referenced), so Email is mapped as an ordinary string and the parameter is sent as a plain string; this assumes the column stores the value in a form directly comparable with the .NET string (no encryption/encoding applied by the type).",
    "No ordering was specified in the NHibernate queries, so the translated SQL has no ORDER BY either; rows come back in whatever order SQL Server returns, as with the source.",
    "The 'tenant' filter-def on ShopOrder was never enabled by a filter parameter in any input query, so no CompanyId condition was added to the order queries.",
    "FindCustomerNames returned IList<object[]> in the source (positional columns CustomerId, Name); per the caller's specification it is translated as List<dynamic> with named columns CustomerId and Name, so the columns are aliased explicitly.",
    "Entity classes were made non-virtual plain classes with public get/set properties, keeping the Equals/GetHashCode overrides of ShopOrder and ShopOrderLine since they encode the composite identities; non-nullable string properties are annotated 'null!;' so the project compiles with nullable reference types enabled.",
    "Each query file is named after its source method with a 'Query' suffix (FindOrdersSinceQuery.cs, ...), one file per query as required; the source repository classes themselves are not translated because only entity and query files are part of the answer.",
    "Parameters use the T-SQL '@' prefix (@since, @companyId, @orderId, @email, @minPrice, @maxPrice); Dapper matches them by name to the anonymous object properties, which keep the source parameter names."
  ]
}
```