FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed in memory, not a column.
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

    // Column ShipTo_Street, stored in the ShipTo object.
    public string? ShipTo_Street
    {
        get => ShipTo.Street;
        set => ShipTo.Street = value;
    }

    // Column ShipTo_City, stored in the ShipTo object.
    public string? ShipTo_City
    {
        get => ShipTo.City;
        set => ShipTo.City = value;
    }

    // Not columns: filled only by a query that joins Customers.
    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = new Address();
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
    "System prompt of the interface (Claude Agent SDK): general agent instructions, including a note on time estimates, and environment details (working directory, platform, shell, OS version, model name, current date); not used for the translation",
    "User's email address, attached automatically by the interface; not used for the translation"
  ],
  "assumptions": [
    "The parameter city may be null. EF Core compares with C# null semantics, so a null city returns the customers whose City is NULL; the SQL reproduces this with an explicit IS NULL condition.",
    "The source query has no ordering, so the translation adds no ORDER BY and the row order is unspecified in both.",
    "The query method keeps the name FindCustomersInCity; its class is named FindCustomersInCityQuery because a C# class cannot contain a method with its own name.",
    "Customer.Label has no setter and is not mapped by EF Core; it is kept as a computed in-memory property and is not read from the database.",
    "The EF Core shadow foreign keys BuyerCustomerId and PayerCustomerId became explicit properties of Order, because Dapper maps columns to properties by name.",
    "The owned type Address is kept as a class; Order additionally has the properties ShipTo_Street and ShipTo_City, named after the columns, which read and write the ShipTo object.",
    "Order.Buyer and Order.Payer are kept as plain properties that Dapper does not fill by itself; no query of the input reads them.",
    "The attributes MaxLength, Precision and Owned and the class ShopContext were dropped, because Dapper has no model configuration; the schema is written in the SQL text."
  ]
}
```