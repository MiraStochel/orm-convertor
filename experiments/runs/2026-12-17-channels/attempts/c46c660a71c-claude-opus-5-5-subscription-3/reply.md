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

        return connection.Query(sql, new { city }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system-reminder with the user's account email address (userEmail). It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "EF Core's relational null semantics for comparing a nullable column with a parameter make 'c.City == city' match rows whose City is NULL when city is null. The SQL reproduces this with '[City] = @city OR ([City] IS NULL AND @city IS NULL)'.",
    "The parameter 'city' is typed string? because the source variable may be null. Dapper sends it as nvarchar, which compares the same way as the NVARCHAR(50) column under the column's collation.",
    "The source query has no OrderBy, so the translation adds no ORDER BY. The row order is unspecified in both the source and the translation.",
    "The query returns a projection, so the method returns List<dynamic> with members CustomerId and Name, named like the members of the anonymous type in the source.",
    "The static class is named FindCustomersInCityQuery because C# does not allow a member to have the same name as its enclosing type. The method keeps the name FindCustomersInCity.",
    "Customer.Label is a computed, read-only property with no column, which EF Core does not map. It is omitted because entity classes must have only properties with a getter and a setter that are named after the columns they read.",
    "The navigation properties Order.Buyer and Order.Payer are replaced by the foreign-key columns BuyerCustomerId (int?) and PayerCustomerId (int). These are the shadow foreign keys EF Core maps by convention.",
    "The owned type Address (Order.ShipTo) is flattened into Order as ShipTo_Street and ShipTo_City, matching the table's columns.",
    "The class Address is kept as a plain class (Street, City) so the input's class names are preserved. The query does not use it.",
    "The [MaxLength] and [Precision] attributes are dropped because they only affect schema generation and parameter facets in EF Core, and the translated code creates no schema."
  ]
}
```