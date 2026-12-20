FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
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

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = new Address();
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], b.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON o.[BuyerCustomerId] = b.[CustomerId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], o.[Total] AS [Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON o.[PayerCustomerId] = p.[CustomerId]
            WHERE p.[Name] = @name
            """;

        return connection.Query<dynamic>(sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city
               OR (o.[ShipTo_City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId] AS [CustomerId],
                   CONCAT(c.[Name], N' (', c.[City], N')') AS [Label]
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) automatically attached the user's account email address as context; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory C:\\exp-client, Windows 11 platform, shell information, the current date 2026-12-20, model name); it was ignored apart from identifying the model name for this report."
  ],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart. Dapper needs no context, and the task forbids configuration and repository classes, so this file has no translated output. Its only setting, the default schema {{schema}}, is written into every SQL text instead.",
    "EF conventions map the navigations Buyer and Payer to the shadow foreign keys BuyerCustomerId and PayerCustomerId. These become explicit properties of Order. The navigation properties are kept, but Dapper does not populate them.",
    "Buyer is optional because it is a nullable reference and its column is nullable. EF therefore translates o.Buyer!.Name as a LEFT JOIN, and BuyerName is NULL for orders without a buyer.",
    "Payer is required because it is a non-nullable reference and its column is NOT NULL. EF therefore uses an INNER JOIN.",
    "The owned type Address maps by table splitting to the columns ShipTo_Street and ShipTo_City. Address keeps its Street and City properties. A plain Query<Order> does not fill Order.ShipTo; that would require multi-mapping. None of the queries returns Order entities.",
    "In FindOrdersPaidBy, Customers.Name is NOT NULL. Plain equality therefore gives the same rows as EF's null semantics: a null name matches no row.",
    "In FindOrdersShippedTo, ShipTo_City is nullable. EF's relational null semantics are reproduced with '= @city OR (column IS NULL AND @city IS NULL)', so a null city matches orders whose ShipTo_City is NULL.",
    "Customer.Label is an unmapped computed property. EF evaluates it on the client in the final projection with C# string concatenation, where null becomes an empty string. The SQL reproduces this with T-SQL CONCAT, which treats NULL as an empty string, and returns it under the alias Label.",
    "Customer.Label is kept as a get-only computed property so that the input's member names are preserved. It maps no column, and Dapper ignores it when materializing.",
    "String parameters are passed as plain strings, so Dapper sends them as nvarchar(4000), or nvarchar(max) for longer values. A fixed-length DbString was not used because it could truncate long values. The comparison itself happens in the database under the same column collation as in EF, so the matched rows are the same.",
    "Each query method lives in a static class named <QueryName>Query, because C# forbids a member from having the same name as its enclosing class.",
    "Every query returns an anonymous projection, so each method returns List<dynamic>. The column aliases match the anonymous members: OrderId, BuyerName, Total, Street, CustomerId and Label.",
    "The source queries have no ORDER BY, so the translations have none either. Row order is assumed not to matter in the comparison.",
    "Validation attributes (MaxLength, Precision, Owned) are dropped from the entity classes. Dapper does not use them, the tables already exist, and no package beyond Dapper is referenced."
  ]
}
```