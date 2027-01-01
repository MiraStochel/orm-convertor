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
            WHERE (@city IS NULL AND [c].[City] IS NULL) OR [c].[City] = @city
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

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

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no counterpart in the output: Dapper has no DbContext, the allowed roles are only CSharpEntity and CSharpQuery, and no repository or configuration is permitted. The table mapping (schema {{schema}}) is carried by the SQL text.",
    "Customer.Label is a get-only computed property that EF Core does not map to a column. It is omitted because entity properties must have a getter and a setter.",
    "The [MaxLength], [Owned] and [Precision] attributes are EF Core mapping metadata and are dropped; the column types are reflected in the C# types (string, decimal) and the SQL text.",
    "Address is kept as a plain class with Street and City, but it is not used by any query. Order is flattened to the actual columns (ShipTo_Street, ShipTo_City) instead of holding an Address, because Dapper maps result columns to properties of the root type and does not map nested owned objects without multi-mapping. This spelling of the two properties is the one Dapper requires for direct mapping.",
    "The navigation properties Order.Buyer and Order.Payer are replaced by the foreign-key columns BuyerCustomerId (int?, nullable as in the table) and PayerCustomerId (int), because navigations are not columns and no query reads orders.",
    "The query class is named FindCustomersInCityQuery, because a C# member cannot have the same name as its enclosing class; the public static method is named FindCustomersInCity as required.",
    "The method returns List<dynamic> because the query returns a projection; the rows carry the columns CustomerId and Name.",
    "The parameter city is typed string? because the source comparison c.City == city accepts a null value, which EF Core translates to a NULL-matching comparison.",
    "The null-aware predicate (@city IS NULL AND City IS NULL) OR City = @city reproduces the EF Core semantics of comparing a nullable column with a nullable parameter: a null city matches rows whose City is NULL, and a non-null city matches by SQL equality under the database collation.",
    "The source query has no OrderBy, so the translation has none either; the row order is whatever SQL Server returns for the same plan, as with the source.",
    "The source has no explicit column aliases; the columns keep their names CustomerId and Name, which are the names of the projection members.",
    "Customer.Name is NOT NULL and is therefore typed string without a nullable annotation; Customer.City is NULL and is typed string?."
  ]
}
```