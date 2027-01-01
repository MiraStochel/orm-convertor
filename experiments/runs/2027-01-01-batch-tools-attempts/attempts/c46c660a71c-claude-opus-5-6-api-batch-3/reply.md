FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

// Table [{{schema}}].[Customers]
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

// Stored in the columns ShipTo_Street and ShipTo_City of [{{schema}}].[Orders]
public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

// Table [{{schema}}].[Orders]
public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    // Column ShipTo_Street, held in ShipTo.
    public string? ShipTo_Street
    {
        get => ShipTo.Street;
        set => ShipTo.Street = value;
    }

    // Column ShipTo_City, held in ShipTo.
    public string? ShipTo_City
    {
        get => ShipTo.City;
        set => ShipTo.City = value;
    }

    // Not a column: reached through BuyerCustomerId, filled only by a query that joins it.
    public Customer? Buyer { get; set; }

    // Not a column: reached through PayerCustomerId, filled only by a query that joins it.
    public Customer Payer { get; set; } = null!;

    // Not a column: filled through ShipTo_Street and ShipTo_City.
    public Address ShipTo { get; set; } = new Address();
}
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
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
            WHERE [c].[City] = @city
               OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it has no bearing on the translation and was not used for it"
  ],
  "assumptions": [
    "The parameter city may be null. EF Core then compares with IS NULL semantics, so the SQL also returns the rows whose City is NULL when @city is NULL.",
    "The source query has no OrderBy, so the order of the rows is unspecified and the SQL has no ORDER BY.",
    "The static class is named FindCustomersInCityQuery, because a C# class cannot contain a method with its own name.",
    "The shadow foreign keys of Order are written as the properties BuyerCustomerId (int?) and PayerCustomerId (int), because Dapper fills properties by column name.",
    "The owned type Address is kept. Order has the additional properties ShipTo_Street and ShipTo_City, named after the columns, which read and write the ShipTo object, so that Dapper fills it without configuration.",
    "Buyer and Payer are kept as plain properties that read no column; they stay null unless a query fills them, as in EF Core without Include.",
    "Customer.Label has no setter and is not mapped in the source; it is kept as a computed property that reads no column.",
    "The attributes MaxLength, Precision and Owned are dropped, because Dapper does not use them and the tables already exist.",
    "ShopContext has no counterpart in Dapper; its default schema is written into the SQL text as [{{schema}}]."
  ]
}
```