FILE: Customer.cs | CSharpEntity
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
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city
               OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (model version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The owned Address type has no separate table, so its columns are represented on Order as ShipTo_Street and ShipTo_City; navigation and computed properties that are not table columns are omitted.",
    "The Customer and Order classes use Table annotations carrying the required schema placeholder.",
    "The null-comparison branch reproduces EF Core null semantics when the city parameter is null.",
    "The projected query returns dynamic rows so that the result members are exactly CustomerId and Name.",
    "The query class is named FindCustomersInCityQuery because a class cannot have the same name as its non-constructor static method, while the method itself keeps the source query name.",
    "The source query file name FindCustomersInCity.query.cs is retained."
  ]
}
```