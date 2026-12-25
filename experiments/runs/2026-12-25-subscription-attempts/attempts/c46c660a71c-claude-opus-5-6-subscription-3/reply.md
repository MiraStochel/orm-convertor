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

FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
    "Interface-supplied system prompt: agent identity, model name, a note on the model's writing speed, and instructions on handling downloaded files; not used in the translation",
    "Interface-supplied environment details: working directory, operating system, shell, current date; not used in the translation",
    "Interface-supplied user e-mail address; not used in the translation"
  ],
  "assumptions": [
    "The parameter city is nullable (string?). EF Core compares with C# null semantics, so a null city returns the customers whose City is NULL; the SQL reproduces this with an explicit IS NULL branch.",
    "The source query has no ordering, so the translation adds no ORDER BY and the row order is unspecified in both.",
    "The projection is returned as dynamic rows with the columns CustomerId and Name.",
    "Entity properties follow the columns they read. In Order, the navigations Buyer and Payer are therefore represented by the foreign key columns BuyerCustomerId (nullable) and PayerCustomerId, which are shadow properties in EF Core.",
    "The owned type Address has no table of its own. Its columns are flattened into Order as ShipTo_Street and ShipTo_City, because Dapper's default mapping matches column names to property names; there is no separate Address class.",
    "Customer.Label is a computed, get-only property that EF Core does not map to a column. It is kept as a computed property and is not read from the database.",
    "The attributes MaxLength, Precision and Owned are dropped because Dapper does not use them.",
    "ShopContext has no counterpart in Dapper. Its default schema is written into the SQL text as {{schema}}.",
    "The static class is named FindCustomersInCityQuery because a C# class cannot contain a method with the name of the class itself."
  ]
}
```