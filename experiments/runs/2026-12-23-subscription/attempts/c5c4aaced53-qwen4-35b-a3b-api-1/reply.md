FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
}

public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}

public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderBuyers
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = @"
            SELECT o.OrderId AS OrderId, b.Name AS BuyerName
            FROM {{schema}}.Orders AS o
            LEFT JOIN {{schema}}.Customers AS b ON b.CustomerId = o.BuyerCustomerId";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPaidBy
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = @"
            SELECT o.OrderId AS OrderId, o.Total AS Total
            FROM {{schema}}.Orders AS o
            INNER JOIN {{schema}}.Customers AS p ON p.CustomerId = o.PayerCustomerId
            WHERE p.Name = @name";

        return connection.Query(sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersShippedTo
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = @"
            SELECT o.OrderId AS OrderId, o.ShipTo_Street AS Street
            FROM {{schema}}.Orders AS o
            WHERE o.ShipTo_City = @city";

        return connection.Query(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerLabels
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId AS CustomerId, CONCAT(c.Name, N' (', c.City, N')') AS Label
            FROM {{schema}}.Customers AS c";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen 3 (the exact point version is not reported by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every query of the input projects into an anonymous type, so each translation returns List<dynamic> with column aliases equal to the anonymous members: OrderId/BuyerName, OrderId/Total, OrderId/Street, CustomerId/Label.",
    "Order.Buyer is a nullable navigation with a nullable foreign key (Orders.BuyerCustomerId), so the relationship is optional and FindOrderBuyers uses a LEFT JOIN, yielding a NULL BuyerName for orders without a buyer, as EF Core would.",
    "Order.Payer is a non-nullable navigation with a non-nullable foreign key (Orders.PayerCustomerId), so the relationship is required and FindOrdersPaidBy uses an INNER JOIN on Customers.",
    "The owned type Address is stored in the prefixed columns of Orders; its members are addressed directly in the SQL (ShipTo_City, ShipTo_Street) and the projected Street keeps the source member name 'Street' rather than the column name.",
    "Customer.Label is a computed CLR member with no column, so FindCustomerLabels computes it in T-SQL. Because C# string concatenation renders a null City as an empty string while '+' concatenation in SQL yields NULL (CONCAT_NULL_YIELDS_NULL is ON), CONCAT(c.Name, N' (', c.City, N')') is used, which treats NULL as the empty string and matches the C# result.",
    "The entity file keeps Customer, Address and Order as plain classes with the input's names and types. No query maps a whole entity row, so no table annotation is needed on them; the only table references are the {{schema}}-qualified ones inside the SQL texts. Customer.Label is kept although it is getter-only, since it is part of the input class and is not read from a column.",
    "ShopContext.cs has no Dapper counterpart: the caller's build allows no DbContext, no configuration and no repository, and the default schema {{schema}} is written into every SQL text instead, so that file produces no output.",
    "The query class names and method names are the file base names (FindOrderBuyers, FindOrdersPaidBy, FindOrdersShippedTo, FindCustomerLabels) and the parameter names are those of the source queries (name, city)."
  ]
}
```