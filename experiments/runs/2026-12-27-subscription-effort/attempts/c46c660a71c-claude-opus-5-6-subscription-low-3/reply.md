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

FILE: Address.cs | CSharpEntity
```csharp
namespace Shop;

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

    public string? ShipTo_Street { get; set; }

    public string? ShipTo_City { get; set; }

    // Not columns: Dapper fills these only through multi-mapping.
    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindCustomersInCity.cs | CSharpQuery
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
            WHERE [c].[City] = @city OR (@city IS NULL AND [c].[City] IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).AsList();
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
    "The interface supplied the user's e-mail address in a system reminder; it was not used.",
    "The interface supplied a system prompt with agent identity, a note on time estimates, and environment details (working directory, platform, shell, OS version, file-handling guidance, model name, knowledge cutoff, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "The parameter city is typed string? because Customer.City is nullable; when it is null the query returns the customers whose City is NULL, as EF Core's default null semantics do.",
    "The source query has no ordering, so the translation has no ORDER BY and the row order is unspecified in both.",
    "The projection is returned as dynamic rows with the columns CustomerId and Name.",
    "Order carries the foreign key columns BuyerCustomerId and PayerCustomerId (shadow properties in EF Core) and the owned-type columns ShipTo_Street and ShipTo_City as properties named after the columns, so that Dapper can map them by name.",
    "The properties Buyer, Payer and ShipTo of Order are kept under their source names, but Dapper does not fill them without multi-mapping; no query of the input reads them.",
    "Customer.Label is kept as a computed read-only property, as in the source; it is not a column.",
    "The EF Core attributes (MaxLength, Precision, Owned) and ShopContext have no counterpart in Dapper and are omitted; the default schema of the context is written into the SQL text.",
    "The static class is named FindCustomersInCityQuery because a C# class cannot contain a method of its own name."
  ]
}
```