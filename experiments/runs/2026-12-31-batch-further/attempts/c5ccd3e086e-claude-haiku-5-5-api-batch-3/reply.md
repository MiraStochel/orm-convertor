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
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = @"
SELECT [c].[CustomerId], [c].[Name]
FROM [{{schema}}].[Customers] AS [c]
WHERE [c].[City] = @city
   OR ([c].[City] IS NULL AND @city IS NULL)";

        return connection.Query(sql, new { city }).AsList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core query `c.City == city` is taken to have null-aware semantics: a non-null city matches rows whose City equals it, and a null city matches rows whose City IS NULL. The SQL reproduces this with `[c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)`.",
    "The column comparison uses the database collation SQL_Latin1_General_CP1_CI_AS, which is case-insensitive and ignores trailing spaces, as EF Core's translation does.",
    "The query has no ORDER BY, as the EF Core source has none, so row order is unspecified; rows are assumed to be compared as multisets.",
    "The result is dynamic rows (List<dynamic>) whose members are CustomerId and Name, matching the anonymous projection of the source.",
    "The static class is named FindCustomersInCityQuery because a nested member with the same name as its enclosing class (FindCustomersInCity) would not compile; the public method is named FindCustomersInCity as required.",
    "The parameter is declared as string? because the source may pass null, and the null-aware SQL handles it.",
    "Dapper sends the string parameter as nvarchar, both for non-null and null values, so no size or type override is set (a fixed size could truncate long inputs and change matches).",
    "Customer.Label is a computed C# property with no column and is not mapped in the entity class.",
    "Order.Buyer and Order.Payer are navigation properties, not columns; the entity carries the foreign-key columns BuyerCustomerId and PayerCustomerId instead. Dapper does not resolve navigations, so none are modelled.",
    "The owned type Address has no table of its own; its columns are mapped as flat properties ShipTo_Street and ShipTo_City on Order, named after the columns as the rules require. No Address.cs file is produced, since nothing reads it.",
    "ShopContext.cs has no Dapper equivalent: its only data-access content is the default schema, which is written as {{schema}} in the SQL text, and the rules forbid repository or configuration classes, so no file is produced for it.",
    "The Order entity file and the Customer entity file are produced for completeness of the mapped tables; the query only uses Customer.",
    "The schema placeholder {{schema}} is written in the table name of the SQL text, as the rules require."
  ]
}
```