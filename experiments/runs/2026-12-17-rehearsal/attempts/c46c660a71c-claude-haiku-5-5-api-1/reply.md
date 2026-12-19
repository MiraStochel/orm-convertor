FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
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

    public string? ShipTo_Street { get; set; }

    public string? ShipTo_City { get; set; }
}
```

FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
  "model": "Claude, Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no translation: its only content is the DbContext subclass and the HasDefaultSchema configuration. Dapper has no context, and the schema is written into every SQL text as [{{schema}}], so no file was produced for it.",
    "Customer.Label is dropped: it is a computed getter-only property with no backing column, and entity properties are required to have a getter and a setter.",
    "The navigation properties Order.Buyer and Order.Payer are dropped, because Dapper does not map navigations. Their foreign-key columns are exposed as BuyerCustomerId (int?) and PayerCustomerId (int).",
    "The owned type Address is flattened in Order into ShipTo_Street and ShipTo_City, the names of the columns it maps to. The Address class is kept as a standalone entity with Street and City, but no query uses it.",
    "EF Core attributes and the [Precision(10, 2)] annotation are dropped, since they are mapping metadata for EF and Dapper does not use them. The DECIMAL(10,2) column type is left to the database.",
    "The free variable city is typed string? because Customer.City is nullable. The null semantics of EF Core's default translation of c.City == city are reproduced in SQL: a null city matches rows where City is NULL.",
    "The source query has no OrderBy, so the translation has none either; the row order is unspecified in both.",
    "The source method is void and discards its result. The translation returns List<dynamic> with the rows, as the task requires.",
    "The projection members are CustomerId and Name, the names given in the source's anonymous type.",
    "The query class is named FindCustomersInCityQuery, because a member cannot have the same name as its enclosing type; the public static method is FindCustomersInCity.",
    "The SQL uses the table alias [c] and the schema placeholder [{{schema}}] in every table reference, as the instructions require. The placeholder is replaced before compilation."
  ]
}
```