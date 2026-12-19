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

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart: the connection is supplied by the caller, so no context, repository or configuration is translated. Its HasDefaultSchema call is expressed by writing {{schema}} in the SQL text.",
    "Table names are the DbSet property names: Customers and Orders. Every SQL text qualifies them as [{{schema}}].[Table].",
    "Customer.Label is a getter-only computed property with no backing field; EF Core does not map it, so it is left out of the entity class (Dapper class properties must have a setter).",
    "Order is flattened to the columns EF Core would create by default: OrderId, Total (decimal(10,2)), BuyerCustomerId (nullable, optional navigation Buyer), PayerCustomerId (required navigation Payer), and the owned Address columns ShipTo_Street and ShipTo_City. Navigation properties are not mapped by Dapper and are not reproduced as properties.",
    "Address.cs is kept as a class mirroring the owned type, although Order does not use it, because Dapper has no owned-type mapping.",
    "The column names of Orders and Customers are assumed to follow EF Core default conventions. No query reads Orders, so they are not exercised.",
    "FindCustomersInCity: the source compares c.City == city, a nullable column with a parameter. The SQL uses a null-safe comparison (City = @city OR both are NULL) so that a null city matches rows with a NULL City, as EF Core's null semantics do for a parameter value.",
    "The method's class is named FindCustomersInCityQuery because a member cannot have the same name as its enclosing type; the method is named FindCustomersInCity as required.",
    "The city parameter is typed string? because the source's City is nullable and nullable reference types are enabled.",
    "The projection {CustomerId, Name} is returned as List<dynamic>, with dynamic rows keyed by CustomerId and Name. The source has no OrderBy, so the SQL has none either; row order is whatever SQL Server returns, as in the source.",
    "The source's Label property is not part of the projection and is not read by the query.",
    "The database collation is assumed to be case-insensitive, as EF Core's string equality would also be evaluated by SQL Server."
  ]
}
```