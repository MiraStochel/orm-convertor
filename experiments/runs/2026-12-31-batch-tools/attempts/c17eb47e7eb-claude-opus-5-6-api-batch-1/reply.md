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

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    private const string Sql = """
        SELECT [o].[OrderId] AS [OrderId], [b].[Name] AS [BuyerName]
        FROM [{{schema}}].[Orders] AS [o]
        LEFT JOIN [{{schema}}].[Customers] AS [b] ON [o].[BuyerCustomerId] = [b].[CustomerId]
        """;

    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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

public static class FindOrdersPaidByQuery
{
    private const string Sql = """
        SELECT [o].[OrderId] AS [OrderId], [o].[Total] AS [Total]
        FROM [{{schema}}].[Orders] AS [o]
        INNER JOIN [{{schema}}].[Customers] AS [p] ON [o].[PayerCustomerId] = [p].[CustomerId]
        WHERE [p].[Name] = @name
        """;

    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        return connection.Query<dynamic>(Sql, new { name }).ToList();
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

public static class FindOrdersShippedToQuery
{
    private const string Sql = """
        SELECT [o].[OrderId] AS [OrderId], [o].[ShipTo_Street] AS [Street]
        FROM [{{schema}}].[Orders] AS [o]
        WHERE [o].[ShipTo_City] = @city
           OR ([o].[ShipTo_City] IS NULL AND @city IS NULL)
        """;

    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        return connection.Query<dynamic>(Sql, new { city }).ToList();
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

public static class FindCustomerLabelsQuery
{
    private const string Sql = """
        SELECT [c].[CustomerId] AS [CustomerId],
               CONCAT([c].[Name], N' (', [c].[City], N')') AS [Label]
        FROM [{{schema}}].[Customers] AS [c]
        """;

    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied by the interface about how to state time estimates; it has no bearing on the translation and was not used for it."
  ],
  "assumptions": [
    "The entity classes are flat and follow the columns: the navigations Buyer and Payer become BuyerCustomerId and PayerCustomerId, and the owned type Address becomes ShipTo_Street and ShipTo_City on Order, so there is no separate Address class.",
    "Customer.Label is a computed, unmapped property without a setter, so it is left out of the entity class and computed in the SQL of FindCustomerLabels.",
    "EF Core evaluates Label on the client, where a null City concatenates as an empty string; CONCAT gives the same result, for example 'Ann ()'.",
    "Buyer is optional, so FindOrderBuyers uses a LEFT JOIN and returns a null BuyerName for orders without a buyer.",
    "FindOrdersShippedTo keeps EF Core's null semantics: a null city matches the rows whose ShipTo_City is NULL. Its parameter is therefore declared as string?.",
    "Customers.Name is NOT NULL, so a null name in FindOrdersPaidBy matches no row, as in the source.",
    "The source queries have no ordering, so the translated queries have none and the row order is not guaranteed.",
    "The static classes carry the suffix Query because a C# method cannot have the same name as its enclosing class; the query methods and the query files keep the names of the input."
  ]
}
```