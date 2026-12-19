FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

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

FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE ([c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL))
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs produces no file: its role (DbContext, DbSet properties, default schema) is taken over by the IDbConnection parameter and by the {{schema}} placeholder written into the SQL text; no file role exists for it.",
    "Tables are Customers and Orders, both in schema {{schema}}; the SQL names them as [{{schema}}].[Customers].",
    "Customer maps to Customers with columns CustomerId (int), Name (nvarchar(100), not null) and City (nvarchar(50), null); the Label property is get-only with no backing field, so EF Core does not map it and it is omitted from the entity.",
    "Order maps to Orders with columns OrderId (int), Total (decimal(10,2)), BuyerCustomerId (int, null, EF default foreign key name), PayerCustomerId (int, EF default foreign key name) and the owned Address columns ShipTo_Street and ShipTo_City (EF default owned-type column names, nvarchar(100) and nvarchar(50), null).",
    "Dapper does not map navigation properties or owned types, so Order carries the foreign key and flattened owned columns instead of the Buyer, Payer and ShipTo navigations; Address is kept as a plain class with Street and City.",
    "The query parameter city is typed string? so that a null value can be passed; the SQL reproduces the null-compensated equality that EF Core 10 generates for a comparison with a nullable parameter: (City = @city OR (City IS NULL AND @city IS NULL)).",
    "The projection is returned as dynamic rows with the members CustomerId and Name, as List<dynamic>.",
    "The query class is named FindCustomersInCityQuery because C# does not allow a member with the same name as its enclosing type; the public static method is FindCustomersInCity, as required.",
    "The source query has no ordering, so the SQL has no ORDER BY; row order is unspecified in both versions.",
    "Comparison semantics for text (case and accent sensitivity) follow the database collation, which is the same for both versions."
  ]
}
```