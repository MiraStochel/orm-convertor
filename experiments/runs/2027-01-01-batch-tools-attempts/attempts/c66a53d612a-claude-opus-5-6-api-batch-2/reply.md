FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[OrderId], b.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON b.[CustomerId] = o.[BuyerCustomerId]
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
    {
        const string sql = """
            SELECT o.[OrderId], o.[Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.[CustomerId] = o.[PayerCustomerId]
            WHERE p.[Name] = @name
            """;

        return connection.Query<dynamic>(sql, new { name }).AsList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        // A null city matches the orders without a city, as the C# comparison of the source does.
        const string sql = """
            SELECT o.[OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city
               OR (o.[ShipTo_City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).AsList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        // CONCAT treats a NULL city as an empty string, as the C# concatenation in Customer.Label does.
        const string sql = """
            SELECT c.[CustomerId], CONCAT(c.[Name], N' (', c.[City], N')') AS [Label]
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext has no Dapper counterpart: its default schema is written into every SQL text as [{{schema}}], and the class itself is not translated.",
    "The owned type Address is flattened into Order as ShipTo_Street and ShipTo_City, and the navigations Buyer and Payer are replaced by the foreign key columns BuyerCustomerId and PayerCustomerId, because the entities are to be named and typed after the columns they read and Dapper maps flat rows by column name.",
    "Customer.Label stays a computed property without a setter, as in the source; it is not a column. FindCustomerLabels computes the same value in SQL with CONCAT, so the expression exists in both places and must be changed together.",
    "A null City gives a label such as 'Name ()', because the source evaluates Label in C#, where null concatenates as an empty string; CONCAT does the same.",
    "FindOrderBuyers uses a LEFT JOIN, so orders without a buyer are returned with a null BuyerName.",
    "FindOrdersShippedTo with a null city returns the orders whose ShipTo_City is NULL, following the null semantics of Entity Framework Core; FindOrdersPaidBy with a null name returns no rows, because Customers.Name is NOT NULL.",
    "The MaxLength and Precision attributes are omitted, because Dapper does not use them and the tables already exist.",
    "No query has an ORDER BY, as in the source, so the order of the rows is not defined."
  ]
}
```