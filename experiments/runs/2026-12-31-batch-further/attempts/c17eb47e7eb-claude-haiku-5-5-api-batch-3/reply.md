FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(50)]
    public string? City { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Orders", Schema = "{{schema}}")]
public class Order
{
    public int OrderId { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    [MaxLength(100)]
    public string? ShipTo_Street { get; set; }

    [MaxLength(50)]
    public string? ShipTo_City { get; set; }
}
```

FILE: Address.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;

namespace Shop;

public class Address
{
    [MaxLength(100)]
    public string? Street { get; set; }

    [MaxLength(50)]
    public string? City { get; set; }
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[OrderId], b.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON b.[CustomerId] = o.[BuyerCustomerId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT o.[OrderId], o.[Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.[CustomerId] = o.[PayerCustomerId]
            WHERE p.[Name] = @name
            """;

        return connection.Query(sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT o.[OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city
            """;

        return connection.Query(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId], CONCAT(c.[Name], N' (', c.[City], N')') AS [Label]
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Customer.Label is a read-only computed property, not a mapped column, so it is left out of the Customer entity. FindCustomerLabels computes it in SQL as CONCAT(Name, N' (', City, N')'), which matches the C# concatenation Name + \" (\" + City + \")\" because CONCAT treats a NULL City as an empty string, as C# does.",
    "Order.Buyer and Order.Payer are navigation properties, not columns, so the Order entity carries the foreign key columns BuyerCustomerId and PayerCustomerId instead.",
    "The owned type Address has no table of its own. Its columns are flattened into Orders as ShipTo_Street and ShipTo_City, so the Order entity holds them as properties with those names. The Address class is kept as a plain class with Street and City, unused by the queries and not mapped to a table.",
    "Entity classes carry [Table(..., Schema = \"{{schema}}\")] where the input maps a table, and use System.ComponentModel.DataAnnotations.Schema for it. The Total precision is expressed as [Column(TypeName = \"decimal(10,2)\")] because the EF Core Precision attribute needs a package the build does not reference.",
    "The query SQL reproduces the joins and filters that EF Core generates: LEFT JOIN for the optional Buyer, INNER JOIN for the required Payer, and the owned ShipTo columns read directly from Orders with no join.",
    "String equality uses = in SQL Server. With the collation SQL_Latin1_General_CP1_CI_AS this is case-insensitive and ignores trailing spaces, which is what EF Core's translation of == produces. The C# == would be case-sensitive; the translation follows the SQL the source produces.",
    "No ORDER BY is added, because the EF Core query has none. Row order is therefore not specified, and the comparison is assumed to be order-insensitive or to rely on the server's natural order.",
    "The query class names carry a Query suffix (for example FindOrderBuyersQuery) because a class cannot have a member of the same name as itself (CS0542).",
    "Dapper's non-generic Query overload returns dynamic rows whose keys are the column aliases, so the projection member names OrderId, BuyerName, Total, Street and Label are set through SQL aliases.",
    "The parameter objects are anonymous types with the property names name and city, so Dapper binds them to @name and @city. The string parameters are assumed to be non-null, since the C# parameters are non-nullable.",
    "The default Dapper command timeout is not set in code, because the environment states it as a caller setting and the translation does not configure the environment.",
    "The schema {{schema}} is written literally in every SQL text and every table attribute, as the rules require."
  ]
}
```