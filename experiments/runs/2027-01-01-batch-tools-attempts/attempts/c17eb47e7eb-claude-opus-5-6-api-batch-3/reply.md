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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    private const string Sql = """
        SELECT [o].[OrderId], [b].[Name] AS [BuyerName]
        FROM [{{schema}}].[Orders] AS [o]
        LEFT JOIN [{{schema}}].[Customers] AS [b] ON [o].[BuyerCustomerId] = [b].[CustomerId]
        """;

    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    private const string Sql = """
        SELECT [o].[OrderId], [o].[Total]
        FROM [{{schema}}].[Orders] AS [o]
        INNER JOIN [{{schema}}].[Customers] AS [p] ON [o].[PayerCustomerId] = [p].[CustomerId]
        WHERE [p].[Name] = @name
        """;

    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
    {
        return connection.Query<dynamic>(Sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    private const string Sql = """
        SELECT [o].[OrderId], [o].[ShipTo_Street] AS [Street]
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

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    private const string Sql = """
        SELECT [c].[CustomerId], CONCAT([c].[Name], N' (', [c].[City], N')') AS [Label]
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
    "A system instruction about my writing speed and how to give time estimates; it has no bearing on this translation and was not used."
  ],
  "assumptions": [
    "The entity classes follow the columns of the tables: the navigations Buyer and Payer of Order become the foreign key properties BuyerCustomerId and PayerCustomerId, and the owned type Address becomes the properties ShipTo_Street and ShipTo_City, so there is no separate Address class.",
    "Customer.Label is not a column and has no setter, so it is left out of the entity class and computed in the SQL of FindCustomerLabels. EF Core evaluates it in .NET, where a null City is concatenated as an empty string; CONCAT does the same, so a customer without a city gets the label 'Name ()'.",
    "FindOrdersShippedTo keeps the C# null semantics of EF Core: a null city returns the orders whose ShipTo_City is NULL.",
    "FindOrdersPaidBy with a null name returns no rows, as in EF Core, because Customers.Name is NOT NULL.",
    "The Buyer navigation is optional, so FindOrderBuyers uses a LEFT JOIN and returns a null BuyerName for orders without a buyer; the Payer navigation is required, so FindOrdersPaidBy uses an INNER JOIN.",
    "The string parameters are declared as string? so that null can be passed.",
    "Each static class is named after its query with the suffix Query, because a C# method cannot have the name of its enclosing class.",
    "The source queries have no OrderBy, so the order of the rows is unspecified and no ORDER BY was added."
  ]
}
```