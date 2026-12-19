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

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = @"SELECT [c].[CustomerId], [c].[Name]
FROM [{{schema}}].[Customers] AS [c]
WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)";

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper equivalent. It only sets the default schema, and every SQL text already names the schema explicitly, so I produced no file for it.",
    "The computed property Customer.Label is not a column, so I left it out of the entity. The query does not use it.",
    "The owned type Address is stored flat in the Orders table, so Order carries ShipTo_Street and ShipTo_City as plain properties. Address is kept as an unmapped class for name fidelity.",
    "The navigation properties Buyer and Payer are replaced by the foreign key columns BuyerCustomerId (nullable) and PayerCustomerId.",
    "EF's null-aware comparison c.City == city is reproduced with 'City = @city OR (City IS NULL AND @city IS NULL)', so a null city matches rows with a null City.",
    "The query returns List<dynamic> with the columns CustomerId and Name, as in the source projection.",
    "The static class is named FindCustomersInCityQuery because C# does not allow a method to share its enclosing class's name. The method keeps the name FindCustomersInCity.",
    "The [MaxLength] and [Precision] annotations and the [Owned] attribute are dropped because Dapper does not use them.",
    "No tools, sources or extra context were used."
  ]
}
```