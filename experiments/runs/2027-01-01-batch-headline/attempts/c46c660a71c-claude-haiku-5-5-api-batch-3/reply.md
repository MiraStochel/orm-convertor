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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not confirmed by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart: Dapper has no context, and no configuration is allowed. Its HasDefaultSchema('{{schema}}') is realized by writing [{{schema}}] in the SQL text, so no file is emitted for it.",
    "Shop.cs is translated to Customer.cs and Order.cs. The owned type Address is not a table and is not a separate entity; its columns are flattened into Order as ShipTo_Street and ShipTo_City, as EF Core maps them. No Address.cs is emitted.",
    "The computed property Customer.Label is not a column and is omitted from the entity.",
    "Entity property names match the column names exactly (including ShipTo_Street and ShipTo_City), because MatchNamesWithUnderscores is false.",
    "Customer.Name is non-nullable (NOT NULL column); Customer.City is nullable. Order.BuyerCustomerId is nullable (int?); PayerCustomerId is non-nullable. The entity classes are not used by the query, which returns dynamic rows.",
    "The query file keeps the name FindCustomersInCity.query.cs. Its class is named FindCustomersInCityQuery, because a class cannot have the same name as a member of it.",
    "The parameter city is typed string? because the input variable may be null in nullable-enabled code.",
    "EF Core null semantics for c.City == city with a possibly null parameter are reproduced: WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL). A null city therefore matches rows whose City is NULL, as the EF-translated query does.",
    "The source query has no ORDER BY and neither does the translation, so row order is unspecified in both, as in the source.",
    "The source projection new { c.CustomerId, c.Name } is returned as dynamic rows with the columns CustomerId and Name.",
    "The source method is void and its result is unused. The translation returns the list, as the calling convention requires.",
    "The SQL is written as a raw string literal inside the method, with the schema placeholder {{schema}} in the bracketed table name."
  ]
}
```