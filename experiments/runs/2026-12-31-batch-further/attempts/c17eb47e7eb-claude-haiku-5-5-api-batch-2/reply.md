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
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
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
            SELECT c.[CustomerId],
                   c.[Name] + N' (' + ISNULL(c.[City], N'') + N')' AS [Label]
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext (DbContext, DbSet properties, OnModelCreating) has no Dapper counterpart and is not translated to a file; the schema is written into every SQL text as {{schema}}.",
    "The owned type Address is not given its own entity class; its columns ShipTo_Street and ShipTo_City are properties of Order, following the EF default column naming.",
    "The computed property Customer.Label is not an entity member (it reads no column); its value is computed in FindCustomerLabels in SQL.",
    "Label reproduces C# string concatenation: a NULL City contributes an empty string, so Name + ' (' + NULL + ')' gives 'Name ()'; this is done with ISNULL(City, N'').",
    "BuyerName is NULL for orders without a buyer, as EF's LEFT JOIN projection of o.Buyer!.Name returns; hence LEFT JOIN.",
    "Payer is a required navigation (non-nullable column with a foreign key), so the join to Customers is an INNER JOIN; the foreign key guarantees the match.",
    "The name comparison uses SQL '=' so that the column collation SQL_Latin1_General_CP1_CI_AS governs it, as in EF's SQL translation of ==, not C# ordinal comparison.",
    "A null name or city parameter yields no rows, as EF's translation of == against a null value does (relational nulls are off by default).",
    "Projection member names are used as column names or aliases: OrderId, BuyerName, Total, Street (alias of ShipTo_Street), CustomerId, Label.",
    "The query methods return List<dynamic> because every query returns a projection.",
    "No ORDER BY is added, as the source query has none; row order is therefore unspecified, as in the source.",
    "Parameters name and city are declared as string? because a null value is possible and is handled as in EF; the Dapper anonymous parameter objects use the source names.",
    "The query classes are named <QueryName>Query because a class cannot share its name with the method it holds.",
    "No explicit command timeout is set in the methods; the 120-second timeout is assumed to be configured by the caller.",
    "Entity property names keep the underscores of the column names (ShipTo_Street, ShipTo_City) as the names of the columns they read."
  ]
}
```