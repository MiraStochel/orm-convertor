FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string Label() => Name + " (" + City + ")";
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
            WHERE ([c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL))
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindCustomersInCity is translated to a parameterised T-SQL statement over [{{schema}}].[Customers]. The null-aware predicate (City = @city OR (City IS NULL AND @city IS NULL)) reproduces EF Core's translation of c.City == city when city is null, so a null argument matches rows whose City is NULL.",
    "The source query has no OrderBy, so the translation has none either; the row order is unspecified in both, as in the source.",
    "The projection new { c.CustomerId, c.Name } is returned as List<dynamic>; the column names match the projection member names.",
    "The static class is named FindCustomersInCityQuery because C# forbids a member having the same name as its enclosing type; the method is named FindCustomersInCity as required.",
    "The source method is void and stores its result in an unused local variable; the translation returns the rows instead.",
    "Customer.Label is a computed, get-only property with no column. Entity properties must have a setter, so it is kept as the method Label() with the same expression.",
    "EF Core attributes (MaxLength, Precision, Owned) are dropped, since Dapper does not use them and the column types come from the database.",
    "The owned type Address is flattened in Order as ShipTo_Street and ShipTo_City, because Dapper maps flat column names to properties and cannot fill nested objects. The Address class is kept as a plain class, but no query uses it.",
    "The navigations Order.Buyer and Order.Payer are replaced by the foreign key columns BuyerCustomerId (int?) and PayerCustomerId (int) that they correspond to in the table. Order is not used by any query.",
    "Shop.cs is split into Customer.cs, Address.cs and Order.cs, one class per file.",
    "ShopContext.cs has no translation: the DbContext, the DbSet properties and HasDefaultSchema have no Dapper counterpart. The schema is written directly in the SQL text as {{schema}}.",
    "Nullable reference types are used as in the source: City is string? and the parameter city is string?. Name keeps the null-forgiving initialiser of the source.",
    "The Dapper anonymous parameter new { city } binds the null argument as a database NULL typed as a string, so the IS NULL branch works when city is null."
  ]
}
```