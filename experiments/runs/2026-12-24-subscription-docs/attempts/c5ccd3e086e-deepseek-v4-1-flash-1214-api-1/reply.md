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
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE ([c].[City] = @city) OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5 (API; exact snapshot not exposed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart because it is EF Core configuration; it was omitted, and its default schema is represented in the Table attributes and SQL text.",
    "The owned Address and the Buyer/Payer/ShipTo relationships were flattened into the Orders column names BuyerCustomerId, PayerCustomerId, ShipTo_Street and ShipTo_City so Dapper can map the Orders table directly; the Address class was retained as the owned value type.",
    "Customer.Label was omitted because it is a computed, read-only, non-column property and the entity-class shape requires public getter/setter properties corresponding to columns.",
    "The City equality includes null compensation so that a null city argument returns rows whose City is null, matching EF Core C# null-equality semantics under SQL Server null semantics."
  ]
}
```