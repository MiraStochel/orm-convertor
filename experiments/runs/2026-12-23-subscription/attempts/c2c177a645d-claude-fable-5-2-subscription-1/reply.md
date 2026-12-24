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

public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's email address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model identity); none of it was used in the translation beyond naming the model in this report."
  ],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart (the task forbids repository and configuration classes), so no file is emitted for it; its only mapping content, the default schema {{schema}}, is written directly into the SQL text.",
    "EF Core compares c.City == city with C# null semantics: when the parameter is null it emits 'City IS NULL'. The SQL reproduces this with 'c.City = @city OR (c.City IS NULL AND @city IS NULL)', and the method parameter is declared 'string?' so that a null argument is accepted without warnings.",
    "The static class is named FindCustomersInCityQuery because a C# member cannot carry the name of its enclosing type; the method keeps the required name FindCustomersInCity.",
    "The query returns List<dynamic> with the columns CustomerId and Name, matching the members of the source projection; no ORDER BY is added because the source query has none.",
    "Customer.Label is kept as a getter-only computed property; EF Core does not map it to a column (it has no setter) and Dapper ignores it as well.",
    "Order is flattened to the columns of the Orders table: the shadow foreign keys of the navigations Buyer and Payer become BuyerCustomerId (int?) and PayerCustomerId (int), and the owned Address ShipTo becomes ShipTo_Street and ShipTo_City, named exactly after the columns because MatchNamesWithUnderscores is false. The navigation properties Buyer, Payer and ShipTo are dropped because no single column backs them.",
    "The class Address is kept as a plain class to preserve the class name of the input; it maps no table of its own and no query uses it.",
    "The @city parameter is sent by Dapper as nvarchar(4000), which compares against the NVARCHAR(50) column under the column's collation in the same way as the EF Core parameter does."
  ]
}
```