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
            WHERE ([c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL))
            """;

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no translated file: it is the EF Core context, has no Dapper counterpart, and the schema is written into the SQL text instead; the roles allowed in the answer are only CSharpEntity and CSharpQuery.",
    "Shop.cs is split into one entity file per class: Customer.cs, Address.cs and Order.cs.",
    "Customer.Label is omitted because it is a computed, get-only property and not a column.",
    "The navigation properties Order.Buyer and Order.Payer are omitted; the foreign key columns BuyerCustomerId and PayerCustomerId are kept as properties of Order.",
    "The owned type Address is flattened into Order as the columns ShipTo_Street and ShipTo_City, which Dapper maps by name. The Address class is kept as a plain class, but Dapper never populates it.",
    "Nullable columns are mapped to nullable C# types (string?, int?); Name is a non-nullable string initialized with null!, as in the input; Total is decimal.",
    "The query class is named FindCustomersInCityQuery, because C# does not allow a member to have the same name as its enclosing type; the public method keeps the name FindCustomersInCity.",
    "The parameter city is typed string? because Customer.City is nullable.",
    "The WHERE clause reproduces the null-aware comparison that EF Core generates for a parameter compared with a nullable column: a null city matches rows whose City is NULL, and a non-null city matches equal values under the database collation.",
    "The source query has no ordering, so no ORDER BY is added; the row order is whatever SQL Server returns for the same plan.",
    "The projection is returned as List<dynamic> through the non-generic Dapper Query method followed by System.Linq's ToList, so that the property names CustomerId and Name are kept.",
    "Dapper's default type handling is relied on for the null city: Dapper sends a typed null string parameter.",
    "The code was not compiled or run; no tool was used to check it."
  ]
}
```