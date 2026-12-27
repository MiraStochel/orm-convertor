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
    "System prompt of the interface: Claude Agent SDK identity, a note on writing speed and time estimates, general handling rules for files and commands, model name and knowledge cutoff (not used for the translation, apart from the model name in this report)",
    "Environment details supplied by the interface: working directory, platform, shell, OS version, current date (not used)",
    "The user's email address, supplied by the interface as a system reminder (not used)"
  ],
  "assumptions": [
    "The parameter city may be null. EF Core's default null semantics make c.City == city match rows whose City is NULL when city is null, so the SQL contains an explicit IS NULL branch.",
    "The source query has no OrderBy, so the translation has none and the row order is unspecified, as in the source.",
    "Customer.Label has no setter and is not mapped by EF Core. It is kept as a computed read-only property and reads no column, although the other entity properties all have a getter and a setter.",
    "The shadow foreign keys BuyerCustomerId and PayerCustomerId and the owned-type columns ShipTo_Street and ShipTo_City are exposed on Order as properties named after their columns.",
    "The source properties Buyer, Payer and ShipTo are kept on Order under their original names. Dapper does not fill them by itself; a query that needs them would use multi-mapping or assign them from the column properties. No query of the input reads Orders.",
    "The mapping attributes MaxLength, Precision and Owned are dropped, because Dapper does not use them and the tables already exist.",
    "ShopContext has no counterpart in Dapper. Its default schema is written directly into the SQL text.",
    "The static class is named FindCustomersInCityQuery, because a C# class cannot contain a method with the same name as the class itself."
  ]
}
```