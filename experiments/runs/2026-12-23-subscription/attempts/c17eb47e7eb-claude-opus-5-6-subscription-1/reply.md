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
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[OrderId], b.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON o.[BuyerCustomerId] = b.[CustomerId]
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
    {
        const string sql = """
            SELECT o.[OrderId], o.[Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON o.[PayerCustomerId] = p.[CustomerId]
            WHERE p.[Name] = @name
            """;

        return connection.Query<dynamic>(sql, new { name }).ToList();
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT o.[OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city
               OR (@city IS NULL AND o.[ShipTo_City] IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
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
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId], CONCAT(c.[Name], N' (', c.[City], N')') AS [Label]
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Supplied by the interface, not used for the translation: a context block with the user's e-mail address (value withheld here as private)",
    "Supplied by the interface, not used for the translation: environment details (working directory, platform, shell, OS version, current date) and general agent instructions",
    "Supplied by the interface, used only for the model field of this report: the model name and ID"
  ],
  "assumptions": [
    "The entity classes are flat and named after the columns: the navigations Buyer and Payer become BuyerCustomerId and PayerCustomerId, and the owned type Address becomes ShipTo_Street and ShipTo_City on Order, so there is no separate Address class.",
    "Customer.Label is a computed property without a setter and without a column, so it is left out of the entity class and computed in the SQL of FindCustomerLabels.",
    "EF Core evaluates Label on the client, where C# concatenation treats a null City as an empty string; CONCAT does the same, so a customer without a city gets 'Name ()'.",
    "FindOrderBuyers uses a LEFT JOIN because Buyer is optional; orders without a buyer are returned with a null BuyerName.",
    "FindOrdersShippedTo follows the C# null semantics of EF Core: a null city matches the orders whose ShipTo_City is NULL.",
    "FindOrdersPaidBy returns no rows for a null name, because Customers.Name is NOT NULL.",
    "The string parameters are declared as string? so that a null argument is accepted without a nullable warning.",
    "Each static class is named after its query with the suffix Query, because a C# method cannot have the name of its enclosing class.",
    "The source queries have no ORDER BY, so the translation adds none and the row order is unspecified in both."
  ]
}
```