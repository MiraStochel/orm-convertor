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

FILE: Address.cs | CSharpEntity
```csharp
namespace Shop;

// Has no table of its own: stored in the ShipTo_* columns of Orders.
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

    // The columns ShipTo_Street and ShipTo_City fill the ShipTo object.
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

    public Address ShipTo { get; set; } = new();

    // Not columns: filled only by a query that joins Customers and maps them.
    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;
}
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    // A null city matches the rows whose City is NULL, as in the source query.
    private const string Sql = """
        SELECT [c].[CustomerId], [c].[Name]
        FROM [{{schema}}].[Customers] AS [c]
        WHERE [c].[City] = @city
           OR ([c].[City] IS NULL AND @city IS NULL)
        """;

    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        return connection.Query<dynamic>(Sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied by the interface about how to state time estimates; it had no bearing on the translation."
  ],
  "assumptions": [
    "The free variable city is a string that may be null. EF Core translates c.City == city with a null parameter to City IS NULL, so the SQL matches rows with a NULL City when city is null.",
    "The source query has no OrderBy, so the translation adds no ORDER BY and the row order is unspecified in both.",
    "ShopContext has no counterpart in Dapper; its default schema is written into the SQL text as {{schema}}.",
    "Order exposes the foreign key columns BuyerCustomerId and PayerCustomerId, which are shadow properties in EF Core, as ordinary properties. Buyer and Payer are kept, but Dapper does not fill them without a multi-mapping query; no input query reads them.",
    "The owned type Address is kept as a plain class. Order.ShipTo_Street and Order.ShipTo_City are named after the columns and read and write the ShipTo object, which always exists because the navigation is required in the source.",
    "Customer.Label stays a computed property without a setter, because it is not a column and is not mapped in the source.",
    "The attributes MaxLength, Precision and Owned are dropped, because Dapper does not use them and the caller creates no schema.",
    "The static class is named FindCustomersInCityQuery, because a C# class cannot contain a method with the name of the class itself."
  ]
}
```