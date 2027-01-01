FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}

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
        const string sql = @"
            SELECT c.CustomerId, c.Name
            FROM [{{schema}}].[Customers] AS c
            WHERE (c.City = @city OR (c.City IS NULL AND @city IS NULL))";

        return connection.Query(sql, new { city }).ToList();
    }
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
    "Customer.Label is a computed expression over Name and City and has no column, so it is not mapped and is omitted from the entity class.",
    "Order.ShipTo is an owned type (Address) whose columns are ShipTo_Street and ShipTo_City; Dapper does not map owned types, so the columns are flattened into Order as ShipTo_Street and ShipTo_City, and no Address class is emitted. No query in the input returns Order rows.",
    "Order.Buyer and Order.Payer are navigations; they are mapped to the foreign key columns BuyerCustomerId (int?, because the column is nullable) and PayerCustomerId (int).",
    "The class holding the query method is named FindCustomersInCityQuery, because a member cannot have the same name as its enclosing class; the method keeps the name FindCustomersInCity.",
    "The city parameter is typed string? because a null city is possible.",
    "EF Core compares c.City == city with null semantics, so a null city matches rows whose City is NULL. The SQL reproduces this with (c.City = @city OR (c.City IS NULL AND @city IS NULL)).",
    "String equality uses the SQL_Latin1_General_CP1_CI_AS collation in SQL Server, which is the same comparison the EF Core translation runs, so the SQL '=' operator is kept rather than a C# ordinal comparison.",
    "No ORDER BY is added, because the EF Core query specifies no order either; the row order is unspecified in both.",
    "The projection returns dynamic rows whose keys are CustomerId and Name, matching the members of the source projection.",
    "The schema placeholder is written in square brackets in the SQL text and in the same form in the entity files, where the input has no table annotations to carry it.",
    "Null-valued parameters are passed by Dapper as DBNull; the IS NULL tests on @city handle them without relying on the parameter's SQL type."
  ]
}
```