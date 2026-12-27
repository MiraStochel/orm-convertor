FILE: Customer.cs | CSharpEntity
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

        return connection.Query(sql, new { city }).ToList();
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
    "The interface supplied a system prompt (agent identity, a note on output speed, working directory, platform, shell, date, model name); apart from the model name used in this report, it was not used for the translation.",
    "The interface supplied the user's email address as context; it was ignored."
  ],
  "assumptions": [
    "The parameter city may be null. EF Core compares with C# null semantics by default, so a null city returns the customers whose City is NULL; the SQL reproduces this explicitly.",
    "The source query has no ordering, so the translation adds no ORDER BY and the row order is unspecified.",
    "Order is mapped flat, with one property per column: the navigations Buyer and Payer become the foreign keys BuyerCustomerId and PayerCustomerId, and the owned ShipTo becomes ShipTo_Street and ShipTo_City, because Dapper does not map navigations or owned types from column names by itself. The class Address therefore has no counterpart.",
    "Customer.Label is kept as a computed get-only property, as in the input; it is not a column and Dapper does not fill it.",
    "ShopContext has no counterpart in Dapper; its default schema is written as {{schema}} in the SQL text.",
    "The mapping attributes MaxLength, Precision and Owned are omitted, because Dapper does not use them and the tables already exist.",
    "The static class is named FindCustomersInCityQuery, because a C# class cannot contain a method with its own name."
  ]
}
```