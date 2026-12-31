FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

}
```

FILE: FindOrderBuyersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        return connection.Query<dynamic>(
            """
            SELECT
                o.OrderId AS OrderId,
                c.Name AS BuyerName
            FROM {{schema}}.Orders AS o
            LEFT JOIN {{schema}}.Customers AS c
                ON c.CustomerId = o.BuyerCustomerId
            """).ToList();
    }
}
```

FILE: FindOrdersPaidByQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        return connection.Query<dynamic>(
            """
            SELECT
                o.OrderId AS OrderId,
                o.Total AS Total
            FROM {{schema}}.Orders AS o
            INNER JOIN {{schema}}.Customers AS c
                ON c.CustomerId = o.PayerCustomerId
            WHERE c.Name = @name
            """,
            new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedToQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        return connection.Query<dynamic>(
            """
            SELECT
                o.OrderId AS OrderId,
                o.ShipTo_Street AS Street
            FROM {{schema}}.Orders AS o
            WHERE o.ShipTo_City = @city
               OR (o.ShipTo_City IS NULL AND @city IS NULL)
            """,
            new { city }).ToList();
    }
}
```

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        return connection.Query<dynamic>(
            """
            SELECT
                c.CustomerId AS CustomerId,
                c.Name + N' (' + COALESCE(c.City, N'') + N')' AS Label
            FROM {{schema}}.Customers AS c
            """).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact version not exposed in this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EF Core conventions and the supplied table definitions map Order.Buyer to BuyerCustomerId and Order.Payer to PayerCustomerId.",
    "The owned Address ShipTo maps to Orders.ShipTo_Street and Orders.ShipTo_City, as supplied by the database definition.",
    "Customer.Label uses C# string-concatenation semantics, treating a null City as an empty string; FindCustomerLabels reproduces this in SQL.",
    "The input does not state the nullability of the free variables of FindOrdersPaidBy and FindOrdersShippedTo; both parameters are declared as string. FindOrdersShippedTo handles a runtime null city with null-safe equality to match EF Core null semantics, while a null name in FindOrdersPaidBy matches no rows because Customers.Name is NOT NULL."
  ]
}
```