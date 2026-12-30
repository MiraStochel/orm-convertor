FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQueries
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string city)
    {
        const string sql = "SELECT CustomerId, Name FROM [{{schema}}].[Customers] WHERE City = @city";
        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Fable5",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The class holding the query method is named FindCustomersInCityQueries because C# forbids a member with the same name as its enclosing type (CS0542); the query method itself keeps the name FindCustomersInCity as required.",
    "The computed property Customer.Label reads no column and has no setter, so it was left out of the Dapper entity class; entity classes carry only get/set properties named after columns.",
    "The owned type Address has no table of its own, so Order was flattened onto the Orders columns: BuyerCustomerId, PayerCustomerId and the owned columns ShipTo_Street and ShipTo_City (kept under their exact column names, since DefaultTypeMap.MatchNamesWithUnderscores is false); the Address class itself was kept for fidelity to the input.",
    "ShopContext (DbContext, DbSet, OnModelCreating) has no Dapper counterpart; no configuration or repository class is produced, and the schema placeholder {{schema}} is written directly into the SQL text of every query.",
    "FindCustomersInCity projects an anonymous type in the source, so the translation returns List<dynamic> with columns CustomerId and Name; the free variable city is passed as a string parameter named @city.",
    "No queries beyond FindCustomersInCity exist in the input, so only that one query file was produced."
  ]
}
```