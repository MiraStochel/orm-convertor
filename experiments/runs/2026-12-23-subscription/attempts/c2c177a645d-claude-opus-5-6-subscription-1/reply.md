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
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = @"
            SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name]
            FROM [{{schema}}].[Customers] AS c
            WHERE c.[City] = @city OR (c.[City] IS NULL AND @city IS NULL)";

        return connection.Query(sql, new { city }).ToList();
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
    "A system reminder supplied by the interface with the user's email address; not used in the translation",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name) and general agent instructions; only the model name was used, for this report"
  ],
  "assumptions": [
    "The parameter city may be null. EF Core compares with C# null semantics, so a null city returns the customers whose City is NULL; the SQL reproduces this with an explicit IS NULL branch, and the parameter is declared as string?.",
    "The source query has no ORDER BY, so the order of the rows is unspecified and none was added.",
    "ShopContext.cs has no counterpart in Dapper: its default schema is written into the SQL text, and its table names Customers and Orders come from the DbSet names.",
    "The navigations Order.Buyer and Order.Payer are represented by the foreign key columns they map to by convention, BuyerCustomerId (nullable) and PayerCustomerId, because Dapper does not populate navigations by itself.",
    "The owned type Address has no table of its own. Its columns are flattened into Order as ShipTo_Street and ShipTo_City, named after the columns so that Dapper maps them by name; the class Address and the property Order.ShipTo are therefore omitted.",
    "Customer.Label is a computed property without a setter and is not mapped to a column by EF Core. It is kept as a computed property although it has no setter; Dapper does not write to it and no query selects it.",
    "The attributes MaxLength, Precision and Owned are dropped, because Dapper does not use them and the tables already exist.",
    "The query class is named FindCustomersInCityQuery, following the naming of the example; the method is named FindCustomersInCity."
  ]
}
```