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

public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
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
            WHERE ([c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL));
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
    "The EF Core owned Address is flattened into the Orders columns ShipTo_Street and ShipTo_City; Order exposes those exact column names because Dapper's default mapping does not enable underscore matching. Address is retained as a plain class without a table annotation.",
    "The computed Label property and navigation properties are omitted because they are not database columns; the shadow foreign-key columns are represented as BuyerCustomerId and PayerCustomerId.",
    "The city parameter is declared as string? and the SQL includes null-equality compensation so a null city matches NULL City values as in the source C# expression.",
    "The projection is returned as List<dynamic>; Dapper row members carry the projection names CustomerId and Name.",
    "Table annotations and SQL use {{schema}} as required."
  ]
}
```