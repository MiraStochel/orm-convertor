FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string Sku { get; set; }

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

FILE: FindOrderLinesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
{
    return connection.Query<ShopOrderLine>(
        """
        SELECT *
        FROM {{schema}}.ShopOrderLines AS l
        WHERE l.CompanyId = @companyId AND l.OrderId = @orderId
        """, new { companyId, orderId }).ToList();
}
}
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
public static List<dynamic> FindCustomerNames(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT c.CustomerId, c.Name
        FROM {{schema}}.ShopCustomers AS c
        """).ToList();
}
}
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.UnitPrice > @minPrice
        """, new { minPrice }).ToList();
}
}
```

FILE: FindOrdersSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
{
    return connection.Query<ShopOrder>(
        """
        SELECT *
        FROM {{schema}}.ShopOrders AS o
        WHERE o.PlacedAt >= @since
        """, new { since }).ToList();
}
}
```

FILE: FindCustomerByEmailQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
{
    return connection.Query<ShopCustomer>(
        """
        SELECT *
        FROM {{schema}}.ShopCustomers AS c
        WHERE c.Email = @email
        """, new { email }).ToList();
}
}
```

FILE: FindClearanceProductsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.UnitPrice <= @maxPrice
        """, new { maxPrice }).ToList();
}
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindOrdersSince: the <filter name=\"tenant\"> of ShopOrder applies only when a session enables it, and OrderRepository.FindOrdersSince enables no filter, so the source query returns every row of ShopOrders with PlacedAt >= :since; the query is written with no CompanyId condition.",
    "FindCustomerByEmail: the NHibernate type 'Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure' is not part of the input, so its conversion of the :email parameter (and of the column value) cannot be reproduced; the query compares [Email] with the plain parameter value, which returns the same rows only if that type stores the value unchanged. This is the one query where the input does not hold what it needs.",
    "FindClearanceProducts: the named query \"ShopProduct.Clearance\" is not defined anywhere in the input mapping, so its body is unknown; it is written as the products whose UnitPrice is at most the single parameter it takes (UnitPrice <= @maxPrice). A further condition such as IsDiscontinued = 1 was not added, because neither the mapping nor the call states one.",
    "No ORDER BY was added to any query: no source query states one, so the row order is unspecified on both sides.",
    "Every entity query is 'SELECT *' from the one table of the entity, with the schema {{schema}}; the column names of the tables are the property names, so Dapper's default map (DefaultTypeMap.MatchNamesWithUnderscores = false) binds them without a column mapping.",
    "The parameters keep the names of the source methods (since, companyId, orderId, email, minPrice, maxPrice) and are bound as named parameters @since, @companyId, ...; a DateTime is passed as a parameter without conversion, so DATETIME2(3) values are compared without loss.",
    "The .sql artifacts of the program's own representation (SqlQuery.sql, SqlQuery2.sql, SqlQuery3.sql) are not part of the answer: the form admits only the roles CSharpEntity and CSharpQuery, and the SQL they hold is already in the query files.",
    "The entity classes and the queries the program already generated are left exactly as they were; in particular the Equals/GetHashCode overrides of ShopOrder and ShopOrderLine in the input are not carried into the Dapper entity, since no query needs them."
  ]
}
```