FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? City { get; set; }
}

public class Address
{
    public string? Street { get; set; }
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = @"
            SELECT c.CustomerId, c.Name
            FROM [{{schema}}].[Customers] AS c
            WHERE c.City = @city OR (c.City IS NULL AND @city IS NULL)";

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no counterpart in the answer: Dapper has no context, the schema is written into the SQL text instead, and no configuration or repository class is allowed.",
    "Customer.Label is a computed C# property with no column, so it is not mapped and is left out of the entity class.",
    "The owned type Address is stored in the columns ShipTo_Street and ShipTo_City of Orders. Dapper does not map nested objects from flat columns, so Order carries those two columns as flat properties. The Address class is kept as a plain class and is not used by any query.",
    "The navigation properties Order.Buyer, Order.Payer and Order.ShipTo are not columns and are replaced by the foreign key columns BuyerCustomerId and PayerCustomerId and by the flat owned-type columns.",
    "The source query has no class name, so the static class is named FindCustomersInCityQuery. A class named FindCustomersInCity would clash with the method of the same name.",
    "The source method returns void. The translation returns List<dynamic> as the task requires, since the query returns a projection.",
    "The parameter city is typed string? because the source allows a null value. The comparison reproduces EF Core's null semantics: a null city matches rows where City IS NULL, and a non-null city matches rows where City equals it. The rule is written as c.City = @city OR (c.City IS NULL AND @city IS NULL), because with ANSI_NULLS on a plain = would never match NULL.",
    "String equality is left to the database collation SQL_Latin1_General_CP1_CI_AS, as EF Core also does, so the C# case-sensitive == of the source is not applied.",
    "The source has no OrderBy, so the translation has no ORDER BY either. The row order is the one SQL Server returns for the same plan.",
    "The table is written as [{{schema}}].[Customers] with brackets around the schema and the table name, which is valid for any plain schema identifier.",
    "The query file keeps the input file name FindCustomersInCity.query.cs, which ends in .cs as the role requires.",
    "The implicit usings System.Collections.Generic and System.Linq are repeated in the query file, as in the worked example. Dapper's Query extension and ToList are used exactly as written."
  ]
}
```