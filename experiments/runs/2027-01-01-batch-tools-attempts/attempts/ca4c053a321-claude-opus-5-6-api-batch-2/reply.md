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

    // The two columns of the address; they read and write ShipTo.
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

    // Not columns: Buyer and Payer are filled by a query that joins Customers.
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
            SELECT c.[CustomerId], c.[Name]
            FROM [{{schema}}].[Customers] AS c
            WHERE c.[City] = @city OR (c.[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The parameter city may be null. Entity Framework Core compares with C# null semantics, so a null city returns the customers whose City is NULL; the SQL text reproduces this with an explicit IS NULL branch.",
    "The source query has no ordering, so the translation adds no ORDER BY and the order of the rows is unspecified.",
    "ShopContext has no counterpart in Dapper; its default schema is written into the SQL text, and its table names are in the SQL text and in comments of the entity classes.",
    "The shadow foreign keys BuyerCustomerId and PayerCustomerId and the columns ShipTo_Street and ShipTo_City became properties of Order, because Dapper matches columns to properties by name. The two ShipTo_ properties read and write the owned object ShipTo.",
    "Buyer and Payer are kept as plain properties that Dapper does not fill by itself; a query that needs them has to join Customers and use multi-mapping. No query of the input reads Order.",
    "Label stays a computed property without a setter, as in the input; it is not a column.",
    "The attributes MaxLength, Precision and Owned were dropped, because Dapper does not read them and the tables already exist."
  ]
}
```