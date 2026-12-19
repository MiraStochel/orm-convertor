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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name
            FROM [{{schema}}].[Customers] AS c
            WHERE (c.City = @city OR (c.City IS NULL AND @city IS NULL))
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Tables are the DbSet property names: Customers and Orders, both in schema {{schema}}, written in brackets in the SQL.",
    "Customer.Label is an expression-bodied getter-only property with no backing field, so EF Core does not map it; it is omitted from the entity because it is not a column and the entity class lists only column-backed properties.",
    "Data annotations (MaxLength, Precision, Owned) are dropped because the entity classes are plain classes with no EF or DataAnnotations dependency; the column types and lengths are not enforced by the translation.",
    "Address is an owned type of Order.ShipTo, so its columns are stored in the Orders table as ShipTo_Street and ShipTo_City. Order therefore carries these two columns as flat properties with the column names, since Dapper maps by name and the property spelling must match the column. The Address class is still emitted as a plain class.",
    "Order.Buyer and Order.Payer are mapped by EF Core convention to the foreign key columns BuyerCustomerId (nullable, because Buyer is optional) and PayerCustomerId (not nullable, because Payer is required). Order has no query in the input, so these are the only shape decisions made for it.",
    "The nullability of the owned ShipTo_Street and ShipTo_City columns is taken as nullable, because their C# properties are nullable.",
    "Customer.Name is taken as a non-nullable column and City as nullable, following the C# nullability of the input.",
    "EF Core compares c.City == city with null-aware semantics when city is a parameter: a null city matches rows whose City is NULL. The SQL reproduces this with (c.City = @city OR (c.City IS NULL AND @city IS NULL)). A plain equality would return no rows for a null city.",
    "String comparison is done by SQL Server with the database's default collation, which is the same comparison EF Core sends to the server.",
    "The source query has no OrderBy, so the row order is not defined; the translation has no ORDER BY either, so the rows are returned in the order SQL Server produces them.",
    "The projection is returned as dynamic rows with the members CustomerId and Name, read with Query<dynamic>. The method returns List<dynamic> as the rule for projections requires.",
    "The query class is named FindCustomersInCityQuery, because a C# member cannot have the same name as its enclosing type, and the method is named FindCustomersInCity as required.",
    "The method parameter city is typed string? to match the nullable C# input; the anonymous parameter object new { city } passes the null as a typed string parameter.",
    "The ctx field of the source is replaced by the IDbConnection parameter; ShopContext, its DbSets and its OnModelCreating have no counterpart in the translation, except the schema placeholder in the SQL."
  ]
}
```