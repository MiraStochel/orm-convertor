FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
}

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

FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    private const string Sql = @"
SELECT [c].[CustomerId] AS [CustomerId], [c].[Name] AS [Name]
FROM [{{schema}}].[Customers] AS [c]
WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)";

    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        return connection.Query(Sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached interface note giving the user's account email address - ignored, not used for the translation.",
    "Environment information from the interface's system prompt (working directory, platform, shell, OS version, current date, model name) - ignored except for the model name reported above."
  ],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart (the task forbids repository, configuration and connection-string code), so no file is emitted for it; its default schema is written as [{{schema}}] in the SQL text.",
    "Customer.Label is a get-only computed property that EF Core does not map to a column; it is kept as a get-only computed property and is never selected from the database.",
    "The navigations Order.Buyer and Order.Payer are replaced by their foreign key columns BuyerCustomerId (int?) and PayerCustomerId (int), because Dapper entity properties are named and typed after the columns they read.",
    "The owned type Address is flattened into Order as ShipTo_Street and ShipTo_City, the columns EF Core maps it to; no separate Address class is emitted, since it has no table of its own and Dapper populates only flat column-named properties.",
    "The data annotations MaxLength and Precision are dropped: they only describe existing column facets and have no effect in Dapper.",
    "The query class is named FindCustomersInCityQuery, because a C# member cannot have the same name as its enclosing type; the method is named FindCustomersInCity as required.",
    "The parameter city is declared as string? and the predicate includes 'OR ([c].[City] IS NULL AND @city IS NULL)' to reproduce EF Core's C# null semantics: a null city returns the customers whose City is NULL.",
    "The query returns List<dynamic> with the columns CustomerId (int) and Name (string), matching the member names of the source projection; like the source, it has no ORDER BY, so row order is not defined.",
    "Dapper sends the string parameter as nvarchar(4000) where EF Core sends nvarchar(50); both compare as Unicode under the column's collation, so the same rows are returned.",
    "Explicit using directives for System.Collections.Generic and System.Linq are included although the caller supplies them implicitly; the duplicate produces at most a hidden diagnostic."
  ]
}
```