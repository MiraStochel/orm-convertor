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
        WHERE p.IsDiscontinued = 1 AND p.UnitPrice <= @maxPrice
        """, new { maxPrice }).ToList();
}
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Convention: NHibernate filters are disabled unless explicitly enabled by the session, and the supplied code never enables the 'tenant' filter or supplies its companyId. FindOrdersSince is therefore translated without a CompanyId predicate; if an external caller enabled that filter, its companyId is not available through the translated method's signature.",
    "Missing input for FindCustomerByEmail: the input does not contain Shop.Infrastructure.EncryptedStringType or its encryption and decryption algorithm, and Dapper has no registered handler for it. The emitted direct Email comparison is therefore a fallback and cannot be guaranteed to return the same rows or the same decrypted Email values as NHibernate.",
    "Missing input for FindClearanceProducts: the input contains no definition of the named query 'ShopProduct.Clearance'. The emitted query assumes that clearance products are those with IsDiscontinued = true and UnitPrice <= maxPrice.",
    "Convention: the standalone SqlQuery*.sql artifacts in the program's output are omitted because the required answer form permits only CSharpEntity and CSharpQuery files; the SQL is contained in the query methods."
  ]
}
```