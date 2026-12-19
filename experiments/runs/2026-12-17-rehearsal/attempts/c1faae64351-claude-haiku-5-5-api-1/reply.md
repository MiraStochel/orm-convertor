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
            WHERE ([c].[City] = @city) OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no translation file: the only roles allowed are CSharpEntity and CSharpQuery, and the rules forbid repository, configuration or context classes. Its information is carried into the SQL: the DbSet property names give the table names Customers and Orders, and HasDefaultSchema gives the schema {{schema}}, written as [{{schema}}] in every SQL text.",
    "Customer.Label is a read-only computed property with no backing field, so EF Core does not map it; it has no column and is not in the entity class.",
    "Address is an [Owned] type used as the required navigation Order.ShipTo, so its columns are stored in the Orders table with the default prefix: ShipTo_Street (nvarchar(100), null) and ShipTo_City (nvarchar(50), null). Order carries these as flat properties ShipTo_Street and ShipTo_City, named after the columns. The Address class is translated as a plain class with Street and City; Dapper does not map it, and no query uses it.",
    "Order.Buyer and Order.Payer reference Customer without an inverse navigation, so by EF Core convention their foreign key columns are BuyerCustomerId (int, nullable because Buyer is optional) and PayerCustomerId (int, required). Order.Total is decimal(10,2) from the Precision attribute, and OrderId is the primary key.",
    "The entity classes are plain classes: the EF Core and DataAnnotations attributes are dropped, since Dapper does not use them. Customer.Name keeps the non-nullable type with the null-forgiving initializer from the input; City is string?.",
    "The parameter city is declared as string? in the query method, because the source comparison c.City == city compares against a value that may be null.",
    "EF Core null-semantics for c.City == city: a null city matches rows where City IS NULL, and a non-null city matches rows where City equals it. The SQL reproduces this with ([c].[City] = @city) OR ([c].[City] IS NULL AND @city IS NULL).",
    "The query has no ORDER BY, because the source LINQ query has no OrderBy and so defines no order. Row order is therefore whatever SQL Server returns, as in the source.",
    "The projection new { c.CustomerId, c.Name } is returned as dynamic rows by connection.Query(sql, new { city }).ToList(), and the result type is List<dynamic>. The class holding the method is named FindCustomersInCityQuery, because a class cannot share the name of its method.",
    "The file name FindCustomersInCity.query.cs keeps the input name, which ends in .cs as the rules require for role CSharpQuery.",
    "Column names in SQL are bracketed, and table names are written as [{{schema}}].[Customers] with the table alias [c], following the EF Core SQL shape."
  ]
}
```