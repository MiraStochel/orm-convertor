FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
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

[Table("Orders", Schema = "{{schema}}")]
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql =
            "SELECT [o].[OrderId], [c].[Name] AS [BuyerName] " +
            "FROM [{{schema}}].[Orders] AS [o] " +
            "LEFT JOIN [{{schema}}].[Customers] AS [c] ON [o].[BuyerCustomerId] = [c].[CustomerId]";

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
    {
        const string sql =
            "SELECT [o].[OrderId], [o].[Total] " +
            "FROM [{{schema}}].[Orders] AS [o] " +
            "INNER JOIN [{{schema}}].[Customers] AS [c] ON [o].[PayerCustomerId] = [c].[CustomerId] " +
            "WHERE [c].[Name] = @name";

        return connection.Query(sql, new { name }).ToList();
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql =
            "SELECT [o].[OrderId], [o].[ShipTo_Street] AS [Street] " +
            "FROM [{{schema}}].[Orders] AS [o] " +
            "WHERE [o].[ShipTo_City] = @city OR ([o].[ShipTo_City] IS NULL AND @city IS NULL)";

        return connection.Query(sql, new { city }).ToList();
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
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql =
            "SELECT [c].[CustomerId], " +
            "[c].[Name] + N' (' + COALESCE([c].[City], N'') + N')' AS [Label] " +
            "FROM [{{schema}}].[Customers] AS [c]";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An account context block attached automatically by the interface, containing the user's email address; it was ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID); it was used only to name the model in this report."
  ],
  "assumptions": [
    "ShopContext.cs has no counterpart in Dapper, so no file is emitted for it; its default schema {{schema}} is written into every SQL text and into the [Table] attributes instead.",
    "The entity classes stay together in one file, Shop.cs, as in the input. The [Table] attributes come from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework; Dapper ignores them and they only document the mapping.",
    "Order is flattened to the columns of the Orders table: the navigations Buyer and Payer become the foreign-key columns BuyerCustomerId (int?) and PayerCustomerId (int), and the owned ShipTo becomes ShipTo_Street and ShipTo_City, because Dapper has no navigations or owned types.",
    "Address is kept as a plain class without a table of its own, to preserve the class name; it describes the ShipTo_* columns of Orders and no query uses it.",
    "Customer.Label is kept as a getter-only computed property that reads no column, as in the input, where Entity Framework Core does not map it either.",
    "FindCustomerLabels: Entity Framework Core evaluates Label on the client, where a null City concatenates as an empty string. The SQL reproduces this with COALESCE([City], N''), so a customer without a city gets 'Name ()'.",
    "FindOrderBuyers: the optional navigation o.Buyer!.Name becomes a LEFT JOIN, so orders without a buyer are returned with BuyerName NULL.",
    "FindOrdersPaidBy: the required navigation Payer becomes an INNER JOIN. A null name returns no rows in both versions, because Customers.Name is NOT NULL.",
    "FindOrdersShippedTo: Entity Framework Core compares a null parameter as IS NULL, so the SQL adds a null-safe branch and a null city matches orders whose ShipTo_City is NULL. The projection member Street is the alias of ShipTo_Street.",
    "The parameters name and city are declared as string? so that a caller may pass null without a nullable warning; their runtime type is System.String.",
    "No ORDER BY is added, because the source queries have none; row order is as undefined as in the source, and the SQL follows the shape Entity Framework Core generates.",
    "All queries return List<dynamic> (Dapper rows) whose column names are the member names of the source projections: OrderId, BuyerName, Total, Street, CustomerId, Label.",
    "The static classes are named <MethodName>Query, because a C# member cannot carry the name of its enclosing type; the method names equal the query file names.",
    "String parameters are sent with Dapper's default mapping (nvarchar), which matches the NVARCHAR columns and compares under the same column collation as the source."
  ]
}
```