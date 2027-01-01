FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: [{{schema}}].[Customers]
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

// Table: [{{schema}}].[Orders]
public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    // Columns of the owned Address; Dapper fills ShipTo through them.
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

    // Not columns: filled by a query that joins Customers.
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
        // A null city matches the rows without a city, as in the source query.
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The parameter city is a nullable string; a null value matches the rows whose City is NULL, as EF Core's default null semantics do.",
    "ShopContext has no counterpart in Dapper: its default schema is written into the SQL text, and the table names are noted in comments on the entity classes.",
    "The EF shadow foreign keys BuyerCustomerId and PayerCustomerId became explicit properties of Order, because Dapper maps columns to properties by name.",
    "The owned type Address is kept; the columns ShipTo_Street and ShipTo_City are properties of Order that read and write ShipTo.",
    "Buyer and Payer are kept as plain properties that Dapper does not fill by itself; no query of the input uses them.",
    "Customer.Label is kept as a computed, get-only property because it is not a column.",
    "The attributes MaxLength, Precision and Owned were dropped, because Dapper does not use them and the tables already exist.",
    "The source query has no ordering, so the translation adds none."
  ]
}
```