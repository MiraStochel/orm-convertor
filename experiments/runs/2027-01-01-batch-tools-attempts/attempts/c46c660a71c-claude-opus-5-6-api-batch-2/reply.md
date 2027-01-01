FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: [{{schema}}].[Customers]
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

// Stored in the columns ShipTo_Street and ShipTo_City of [{{schema}}].[Orders].
public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

// Table: [{{schema}}].[Orders]
public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    // The two ShipTo_ columns are stored in the ShipTo object.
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

    // Not columns: filled only by a query that joins Customers and maps them.
    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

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
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it has no bearing on the translation and was not used in it"
  ],
  "assumptions": [
    "The parameter city may be null. EF Core then compares with IS NULL by default, so the SQL returns the customers without a city in that case.",
    "The source query has no ORDER BY, so the order of the rows is unspecified and the translation adds none.",
    "The query returns List<dynamic> whose columns are CustomerId and Name, as in the source projection.",
    "The static class is named FindCustomersInCityQuery because a C# class cannot contain a method with its own name.",
    "The shadow foreign keys of Order (BuyerCustomerId, PayerCustomerId) and the columns of the owned type (ShipTo_Street, ShipTo_City) became explicit properties named after their columns, because Dapper maps by column name.",
    "ShipTo_Street and ShipTo_City read and write the ShipTo object, so the Address of the source is kept and is filled when Dapper maps a row; ShipTo is initialised to an empty Address for this reason.",
    "Buyer and Payer are kept as plain properties; Dapper does not load them unless a query joins and maps them, and no input query does.",
    "Customer.Label is kept as a computed property without a setter, as in the source; it is not a column.",
    "ShopContext has no counterpart in Dapper; its default schema is written into the SQL text. The attributes MaxLength, Precision and Owned were dropped because Dapper does not use them."
  ]
}
```