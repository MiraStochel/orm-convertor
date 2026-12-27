FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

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

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = new();

    // Columns of the owned Address, stored in the ShipTo instance.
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

        return connection.Query<dynamic>(sql, new { city }).ToList();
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
    "System prompt supplied by the interface: Claude Agent SDK agent role, a note on time estimates, and environment details (working directory, platform, shell, OS version, file-handling guidance, model name, current date); not used for the translation",
    "User's email address, supplied by the interface as a context reminder; ignored"
  ],
  "assumptions": [
    "The parameter city is a nullable string. EF Core's default null semantics are kept: when city is null, the query returns the customers whose City is NULL.",
    "The source query has no ordering, so no ORDER BY was added and the row order is unspecified, as in the source.",
    "The query class is named FindCustomersInCityQuery because a C# class cannot contain a method with the class's own name; the method and the file keep the query name.",
    "The projection is returned as dynamic rows with the columns CustomerId and Name.",
    "The shadow foreign keys of Order are exposed as the properties BuyerCustomerId and PayerCustomerId, named after their columns.",
    "Buyer and Payer are kept as plain properties; Dapper does not load them automatically, and a query that needs them would have to use multi-mapping.",
    "The owned type Address is kept as the property ShipTo, initialised to an empty instance; the properties ShipTo_Street and ShipTo_City match the column names and forward to it.",
    "The EF Core attributes (Owned, Precision) and the MaxLength annotations were dropped, because Dapper does not use them and the tables already exist.",
    "ShopContext has no counterpart in Dapper; its default schema is written into the SQL text as {{schema}}."
  ]
}
```