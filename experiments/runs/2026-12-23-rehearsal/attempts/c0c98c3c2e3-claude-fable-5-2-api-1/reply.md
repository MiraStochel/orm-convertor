FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed in memory, not a column (the source does not map it either).
    public string Label => Name + " (" + City + ")";
}

public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    // Foreign key column behind the optional navigation Order.Buyer of the source.
    public int? BuyerCustomerId { get; set; }

    // Foreign key column behind the required navigation Order.Payer of the source.
    public int PayerCustomerId { get; set; }

    // Columns of the owned Address (Order.ShipTo of the source), stored in the Orders table.
    public string? ShipTo_Street { get; set; }

    public string? ShipTo_City { get; set; }
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    private const string Sql =
        "SELECT o.[OrderId] AS [OrderId], c.[Name] AS [BuyerName] " +
        "FROM [{{schema}}].[Orders] AS o " +
        "LEFT JOIN [{{schema}}].[Customers] AS c ON o.[BuyerCustomerId] = c.[CustomerId]";

    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    private const string Sql =
        "SELECT o.[OrderId] AS [OrderId], o.[Total] AS [Total] " +
        "FROM [{{schema}}].[Orders] AS o " +
        "INNER JOIN [{{schema}}].[Customers] AS c ON o.[PayerCustomerId] = c.[CustomerId] " +
        "WHERE c.[Name] = @name";

    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
    {
        return connection.Query(Sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    private const string Sql =
        "SELECT o.[OrderId] AS [OrderId], o.[ShipTo_Street] AS [Street] " +
        "FROM [{{schema}}].[Orders] AS o " +
        "WHERE o.[ShipTo_City] = @city OR (o.[ShipTo_City] IS NULL AND @city IS NULL)";

    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        return connection.Query(Sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    private const string Sql =
        "SELECT c.[CustomerId] AS [CustomerId], " +
        "c.[Name] + N' (' + COALESCE(c.[City], N'') + N')' AS [Label] " +
        "FROM [{{schema}}].[Customers] AS c";

    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart (the task allows no context, repository or configuration class), so it is not emitted; its default schema is written as [{{schema}}] in every SQL text.",
    "Shop.cs is kept as one entity file. Order is flattened to the columns of the Orders table: the navigations Buyer and Payer become the foreign key columns BuyerCustomerId (int?) and PayerCustomerId (int), and the owned Address becomes ShipTo_Street and ShipTo_City, because Dapper matches property names to column names. No separate Address class is emitted, since it maps no table of its own.",
    "Customer.Label is kept as a getter-only computed property with no setter, because it is not a column; Dapper ignores it when materializing.",
    "FindOrderBuyers: Buyer is an optional navigation, so EF Core uses a LEFT JOIN and returns orders without a buyer with BuyerName = NULL; the translation does the same.",
    "FindOrdersPaidBy: Payer is a required navigation, so an INNER JOIN is used. A null name returns no rows in both versions, because Customers.Name is NOT NULL.",
    "FindOrdersShippedTo: EF Core turns a null city into ShipTo_City IS NULL, so the SQL carries an explicit null-safe comparison. The projected column is aliased Street to match the projection member name.",
    "FindCustomerLabels: Label is unmapped, so EF Core evaluates it on the client, where a null City concatenates as an empty string ('Name ()'). The SQL reproduces this with COALESCE(City, N'') instead of letting the concatenation yield NULL.",
    "All queries return List<dynamic> (Dapper rows) whose column names equal the member names of the source projections. No ORDER BY is added, since the source queries define no order.",
    "Each static class is named <QueryName>Query, because a C# class cannot contain a method with its own name; the method carries the name of the query file.",
    "The string parameters are declared string? so that a null argument compiles without warnings; Dapper sends them as nvarchar, which compares identically to the nvarchar columns under the given collation.",
    "The explicit using directives for System.Collections.Generic and System.Linq duplicate the caller's implicit usings on purpose, so that each file is self-contained."
  ]
}
```