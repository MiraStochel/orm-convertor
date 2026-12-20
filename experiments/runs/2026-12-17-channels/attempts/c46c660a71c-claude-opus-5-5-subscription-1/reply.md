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
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = @"
SELECT [c].[CustomerId], [c].[Name]
FROM [{{schema}}].[Customers] AS [c]
WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)";

        return connection.Query<dynamic>(sql, new { city }).ToList();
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
    "The interface automatically attached a 'userEmail' context item (the user's email address). It was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, file-handling guidance, current date, model name). It was ignored for the translation, except for the model name used in this report."
  ],
  "assumptions": [
    "The parameter 'city' is a nullable string (string?), because it is compared with the nullable column City.",
    "EF Core's null semantics for 'c.City == city' with a nullable parameter are reproduced as '[c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)'. A null 'city' therefore returns customers whose City is NULL.",
    "'city' is passed as a plain string, so Dapper sends nvarchar(4000), or nvarchar(max) for longer values. This avoids the truncation that a fixed size of 50 could cause, and comparison results match EF Core's nvarchar(50) parameter.",
    "The source query has no OrderBy, so the translation imposes no ordering either. The row order is whatever SQL Server returns.",
    "The projection returns dynamic rows with the members CustomerId and Name, named after the anonymous type's members.",
    "The query method is placed in a static class named 'FindCustomersInCityQuery'. The task does not name the class, and a class named exactly like its method is not allowed in C#.",
    "Customer.Label is a computed, non-mapped, get-only property and is omitted, because entity classes must contain only properties with a getter and a setter.",
    "The owned type Address is kept as a plain class. Its columns in Orders are mapped flat on Order as ShipTo_Street and ShipTo_City, the column names Dapper matches by default.",
    "The shadow foreign keys of Order are exposed as BuyerCustomerId (int?) and PayerCustomerId (int), after the table columns.",
    "The navigation properties Buyer, Payer and ShipTo are kept on Order as nullable properties for optional multi-mapping. No Dapper query in this translation populates them.",
    "Order.Payer is declared nullable (Customer?) instead of non-nullable with '= null!'. Plain Dapper queries never populate it, so a nullable type states this honestly."
  ]
}
```