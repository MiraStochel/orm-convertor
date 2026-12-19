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
    private const string Sql = """
        SELECT [CustomerId], [Name]
        FROM [{{schema}}].[Customers]
        WHERE ([City] = @city OR ([City] IS NULL AND @city IS NULL))
        """;

    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        return connection.Query<dynamic>(Sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart (DbContext, DbSet and HasDefaultSchema are EF-only), so no file is emitted for it; the schema {{schema}} is written directly into the SQL text as [{{schema}}].",
    "Customer.Label is a get-only computed property with no column, so it is omitted from the entity class; the entity keeps only CustomerId, Name and City.",
    "The Address owned type is flattened into Order as ShipTo_Street and ShipTo_City, which are the column names; no Address class is emitted because no query reads it as an object.",
    "Navigation properties Buyer and Payer are omitted; the foreign-key columns are kept as BuyerCustomerId (int?, nullable column) and PayerCustomerId (int, non-nullable column).",
    "Order.Total is mapped to decimal; the [Precision(10, 2)] attribute only describes the DECIMAL(10,2) column and needs no translation.",
    "EF Core compares c.City == city with null semantics when the parameter may be null, so the SQL matches NULL to NULL: WHERE ([City] = @city OR ([City] IS NULL AND @city IS NULL)). The parameter is typed string? to allow null.",
    "The source query has no OrderBy, so no ORDER BY is added; row order is not guaranteed by either EF Core or SQL Server, and comparison should be done as a set or with an explicit order.",
    "The query class is named FindCustomersInCityQuery because a C# class cannot share its name with the method FindCustomersInCity inside it; the public static method is FindCustomersInCity as required.",
    "The projection is returned as List<dynamic>, with rows whose members are named CustomerId and Name, taken from the SQL column aliases.",
    "The file names keep the input's FindCustomersInCity.query.cs form, which ends in .cs as required for the CSharpQuery role.",
    "The entity classes are not used by the query, since it returns a projection; they are emitted only because the input's entity classes must be translated."
  ]
}
```