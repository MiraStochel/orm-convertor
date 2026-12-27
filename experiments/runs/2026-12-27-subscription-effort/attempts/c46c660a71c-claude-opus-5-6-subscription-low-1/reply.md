FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed in memory; not a column of the table.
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

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    // The columns of the owned type; they read and write ShipTo.
    public string? ShipTo_Street
    {
        get => ShipTo.Street;
        set => ShipTo.Street = value;
    }

    public string? ShipTo_City
    {
        get => ShipTo.City;
        set => ShipTo.City = value;
    }

    // Not columns: filled by a join, where a query needs them.
    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = new();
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
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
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
    "System prompt of the interface (Claude Agent SDK): agent identity, a note on time estimates, and environment details (working directory, platform, shell, OS version, handling of downloaded files, model name, current date); only the model name was used, for this report",
    "System reminder with the user's email address, attached by Claude Code; ignored"
  ],
  "assumptions": [
    "The parameter city is typed string? because the column City is nullable; a null value matches the rows whose City is NULL, as EF Core's null semantics for == do.",
    "The source query has no ORDER BY, so the translation has none and the row order is unspecified in both.",
    "ShopContext has no Dapper counterpart: its default schema is written as {{schema}} in the SQL text, and no file is produced for it.",
    "Customer.Label is kept as a computed read-only property, although it has no setter, because it is not a column and the source defines it that way.",
    "Order exposes the foreign key columns BuyerCustomerId and PayerCustomerId, which are shadow properties in EF Core, and the columns ShipTo_Street and ShipTo_City, which pass through to the ShipTo object, so that Dapper can fill them by column name.",
    "Order.Buyer and Order.Payer are kept as plain properties that Dapper does not fill by itself; no query of the input reads them.",
    "The EF Core attributes Owned and Precision and the MaxLength annotations are dropped because Dapper does not use them.",
    "The static class is named FindCustomersInCityQuery because a C# class cannot contain a method with its own name."
  ]
}
```