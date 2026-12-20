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

    public Customer? Payer { get; set; }

    public Address? ShipTo { get; set; }
}
```

FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    private const string Sql = @"
SELECT [c].[CustomerId], [c].[Name]
FROM [{{schema}}].[Customers] AS [c]
WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL);";

    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        return connection.Query<dynamic>(Sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically supplied a system reminder containing the user's email address as account context; it was ignored and not used in the translation."
  ],
  "assumptions": [
    "The static class holding the query method is named FindCustomersInCityQuery, because C# forbids a member having the same name as its enclosing type (CS0542); the method itself keeps the name FindCustomersInCity.",
    "The free variable 'city' is a nullable string (string?). EF Core's C# null semantics for 'c.City == city' are reproduced with '[c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)', so a null city returns customers whose City is NULL.",
    "The query returns List<dynamic> with columns CustomerId and Name, matching the anonymous projection members.",
    "Customer.Label, a computed and unmapped C# property, is omitted because the entity classes must contain only settable properties that map to columns. Its value can still be computed by the caller as Name + \" (\" + City + \")\".",
    "Order maps the flat columns BuyerCustomerId, PayerCustomerId, ShipTo_Street and ShipTo_City, which correspond to EF's shadow foreign keys and the owned type Address columns with EF's default naming. The navigation properties Buyer, Payer and ShipTo are kept, nullable, for optional use with Dapper multi-mapping; Dapper leaves them null when they are not populated.",
    "Address is kept as a plain class (Street, City) with no [Owned] attribute, since Dapper has no ownership concept.",
    "Dapper has no table-mapping attributes, so the schema {{schema}} appears only in the SQL text.",
    "The string parameter is sent by Dapper's default mapping (nvarchar). The comparison result is the same as EF's nvarchar(50) parameter."
  ]
}
```