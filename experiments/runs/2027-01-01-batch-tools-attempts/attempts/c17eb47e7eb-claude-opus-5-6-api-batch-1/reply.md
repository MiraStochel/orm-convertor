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

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    public string? ShipTo_Street { get; set; }

    public string? ShipTo_City { get; set; }
}
```

FILE: FindOrderBuyers.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[OrderId], [b].[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS [o]
            LEFT JOIN [{{schema}}].[Customers] AS [b] ON [o].[BuyerCustomerId] = [b].[CustomerId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT [o].[OrderId], [o].[Total]
            FROM [{{schema}}].[Orders] AS [o]
            INNER JOIN [{{schema}}].[Customers] AS [p] ON [o].[PayerCustomerId] = [p].[CustomerId]
            WHERE [p].[Name] = @name
            """;

        return connection.Query<dynamic>(sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [o].[OrderId], [o].[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS [o]
            WHERE [o].[ShipTo_City] = @city
               OR ([o].[ShipTo_City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT [c].[CustomerId],
                   [c].[Name] + N' (' + COALESCE([c].[City], N'') + N')' AS [Label]
            FROM [{{schema}}].[Customers] AS [c]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The static class of each query file is named after the query with the suffix 'Query', because a C# class cannot contain a method with its own name; the method keeps the query's name.",
    "The entity classes are flat and follow the columns: Order has BuyerCustomerId, PayerCustomerId, ShipTo_Street and ShipTo_City in place of the navigations Buyer and Payer and the owned object ShipTo. The owned class Address has no table of its own and is therefore not emitted.",
    "Customer.Label is a computed, unmapped property without a setter, so it is left out of the entity class. EF Core evaluates it on the client, where a null City is concatenated as an empty string; FindCustomerLabels reproduces this in SQL with COALESCE([City], N''), so a customer without a city gets 'Name ()'.",
    "Buyer is an optional navigation, so FindOrderBuyers uses a LEFT JOIN and returns orders without a buyer with a null BuyerName. Payer is required, so FindOrdersPaidBy uses an INNER JOIN.",
    "EF Core compares with C# null semantics, so a null city matches the orders whose ShipTo_City is NULL; the parameter is declared as string? and the SQL covers this case. Customers.Name is NOT NULL, so a null name matches no row in either version and needs no extra condition.",
    "No query has an ORDER BY because the source queries define no order; the rows are assumed to be compared without regard to order."
  ]
}
```