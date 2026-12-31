FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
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

[Table("Orders", Schema = "{{schema}}")]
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
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT [CustomerId], [Name]
            FROM [{{schema}}].[Customers]
            WHERE [City] = @city OR ([City] IS NULL AND @city IS NULL);
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs contains only EF Core configuration and has no Dapper counterpart, so it is not emitted; the schema is expressed in the entity table annotations and query SQL.",
    "The owned Address columns and foreign-key navigations of Order are represented by scalar properties named after their database columns so Dapper can map Orders without custom type handlers or split mapping; the Address class is retained as a plain POCO, while the computed Label and navigation properties are omitted.",
    "The anonymous projection is returned as List<dynamic>, preserving the projected column names CustomerId and Name.",
    "The equality comparison includes SQL null compensation so that a runtime null city parameter matches rows whose City is NULL, matching EF Core null semantics.",
    "The city parameter is declared as a non-nullable string as stated in the task, while the generated SQL remains safe if null is supplied at runtime."
  ]
}
```