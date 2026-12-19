FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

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
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The owned type Address is flattened into the Order columns ShipTo_Street and ShipTo_City, since Dapper cannot map an owned type; Address.cs is kept as a plain class without a mapping role.",
    "The navigation properties Buyer and Payer of Order are dropped; the entity maps the foreign key columns BuyerCustomerId and PayerCustomerId instead.",
    "The computed property Label of Customer is dropped: it is not a column, and entity properties must have a getter and a setter.",
    "The EF-only attributes (MaxLength, Precision, Owned) are dropped; only the Table attribute is kept, with Schema set to {{schema}}, to record the table mapping.",
    "The Customer and Order entity classes are not used by the query, which returns dynamic rows; they are translated because every input file must be translated.",
    "The comparison c.City == city is translated with EF Core's null-safe semantics: a null city matches rows where City is NULL, so the WHERE clause is City = @city OR (City IS NULL AND @city IS NULL).",
    "The parameter city is typed string? so that a null argument is accepted, since EF Core's translation handles a null city.",
    "The query has no ORDER BY, because the source LINQ query has no OrderBy; the row order is therefore unspecified, as in the source.",
    "The query class is named FindCustomersInCityQuery, because a C# member cannot have the same name as its enclosing class and the method must be named FindCustomersInCity.",
    "The anonymous projection new { c.CustomerId, c.Name } is returned as List<dynamic> with the members CustomerId and Name.",
    "ShopContext and its OnModelCreating are not translated: the context is an EF Core artifact, and the task forbids repository classes and configuration.",
    "The column names are used as the property names of the entities, so Dapper maps them without a column attribute."
  ]
}
```