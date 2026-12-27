FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

// Rows of the table [{{schema}}].[Customers].
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}

// Rows of the table [{{schema}}].[Orders].
// The owned Address (ShipTo) is stored in the same table, in the columns ShipTo_Street and ShipTo_City.
// The navigations Buyer and Payer are stored as the foreign key columns BuyerCustomerId and PayerCustomerId.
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

FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [c].[CustomerId] AS [CustomerId], [c].[Name] AS [Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a context block with the user's email address (userEmail); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for the report."
  ],
  "assumptions": [
    "The tables follow EF Core conventions: DbSet Customers maps to [{{schema}}].[Customers] and DbSet Orders maps to [{{schema}}].[Orders], with columns named after the properties.",
    "Customer.Label is a get-only computed property that EF Core does not map to a column, so it is omitted from the Dapper entity class.",
    "The owned type Address has no table of its own; EF Core stores Order.ShipTo in the Orders table as the columns ShipTo_Street and ShipTo_City. The Address class is therefore not emitted as a separate entity, and Order carries the flat properties ShipTo_Street and ShipTo_City.",
    "The navigations Order.Buyer and Order.Payer are stored as the shadow foreign key columns BuyerCustomerId (int, nullable) and PayerCustomerId (int, not null), so Order exposes these columns as properties in place of the navigations.",
    "ShopContext.cs has no Dapper counterpart, since the answer may contain no context, repository or configuration; its mapping information (schema and table names) is carried by the SQL text and by comments in Shop.cs.",
    "The static class is named FindCustomersInCityQuery, because a C# class cannot contain a member with the same name as the class; the method keeps the name FindCustomersInCity.",
    "The parameter city is declared as string? and the SQL adds an IS NULL branch, to reproduce EF Core's C# null semantics: a null city returns the customers whose City is NULL.",
    "The source query has no ORDER BY, so none is added; row order is not defined in either version.",
    "The query returns List<dynamic> with the columns CustomerId and Name, named after the members of the source projection."
  ]
}
```