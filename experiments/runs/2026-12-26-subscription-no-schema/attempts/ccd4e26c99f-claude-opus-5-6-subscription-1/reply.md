FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed in memory, not a column of the table.
    public string Label => Name + " (" + City + ")";
}
```

FILE: Address.cs | CSharpEntity
```csharp
namespace Shop;

// Stored in the columns ShipTo_Street and ShipTo_City of the table Orders.
public class Address
{
    public string? Street { get; set; }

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

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = new Address();

    // Column ShipTo_Street, kept in ShipTo.
    public string? ShipTo_Street
    {
        get => ShipTo.Street;
        set => ShipTo.Street = value;
    }

    // Column ShipTo_City, kept in ShipTo.
    public string? ShipTo_City
    {
        get => ShipTo.City;
        set => ShipTo.City = value;
    }
}
```

FILE: FindOrderBuyers.cs | CSharpQuery
```csharp
using System.Data;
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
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
using System.Data;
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
               OR (@city IS NULL AND [o].[ShipTo_City] IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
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
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        // CONCAT treats NULL as an empty string, as C# string concatenation does.
        const string sql = """
            SELECT [c].[CustomerId], CONCAT([c].[Name], N' (', [c].[City], N')') AS [Label]
            FROM [{{schema}}].[Customers] AS [c]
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
    "A system reminder with the user's email address, supplied by the interface; ignored, not used in the translation",
    "A system prompt with general agent instructions, a note on output speed, and environment information (working directory, platform, shell, OS version, date, model name); not used in the translation, except the model name for this report"
  ],
  "assumptions": [
    "The tables carry the EF Core convention names, taken from the DbSet properties: Customers and Orders, in the schema {{schema}}.",
    "The foreign keys of Order are the shadow properties EF Core names by convention: BuyerCustomerId (nullable, optional navigation) and PayerCustomerId (not nullable, required navigation). They were added to the class Order as properties.",
    "The owned type Address is stored in the table Orders in the columns ShipTo_Street and ShipTo_City. Order keeps the property ShipTo and has the additional properties ShipTo_Street and ShipTo_City, which write into ShipTo, because Dapper maps columns to properties by name.",
    "Buyer is optional, so its query uses a LEFT JOIN and returns a null BuyerName for an order without a buyer; Payer is required, so its query uses an INNER JOIN.",
    "Customer.Label is not a column: EF Core does not map a property without a setter and evaluates it on the client in the final projection. It stays a computed read-only property in the entity class, an exception to the getter-and-setter rule, and the query computes it with CONCAT, so that a NULL City gives 'Name ()' as in C#.",
    "EF Core compares with C# null semantics, so a null city matches the orders whose ShipTo_City is NULL; the SQL reproduces this. A null name matches no row, because Customers.Name is not nullable. Both parameters are declared as string? for this reason.",
    "Each static class is named after its query with the suffix Query, because a C# method cannot have the name of its enclosing class; the methods keep the names of the queries.",
    "The source queries have no ordering, so the translation adds none and the order of the rows is not defined.",
    "The placeholder {{schema}} is replaced with a plain schema name without brackets, so it is written inside square brackets.",
    "The code was neither compiled nor run."
  ]
}
```