FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

// Maps [{{schema}}].[Customers].
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed in memory, not a column; Dapper ignores it because it has no setter.
    public string Label => Name + " (" + City + ")";
}

// Value object for the ShipTo_* columns of [{{schema}}].[Orders];
// it is filled when a query aliases ShipTo_Street AS Street and ShipTo_City AS City.
public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}

// Maps [{{schema}}].[Orders]; property names equal the column names.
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
        const string sql = """
            SELECT [o].[OrderId], [c].[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS [o]
            LEFT JOIN [{{schema}}].[Customers] AS [c] ON [o].[BuyerCustomerId] = [c].[CustomerId]
            """;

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
        const string sql = """
            SELECT [o].[OrderId], [o].[Total]
            FROM [{{schema}}].[Orders] AS [o]
            INNER JOIN [{{schema}}].[Customers] AS [c] ON [o].[PayerCustomerId] = [c].[CustomerId]
            WHERE [c].[Name] = @name
            """;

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
        const string sql = """
            SELECT [o].[OrderId], [o].[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS [o]
            WHERE [o].[ShipTo_City] = @city
               OR ([o].[ShipTo_City] IS NULL AND @city IS NULL)
            """;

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
        const string sql = """
            SELECT [c].[CustomerId], CONCAT([c].[Name], N' (', [c].[City], N')') AS [Label]
            FROM [{{schema}}].[Customers] AS [c]
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached interface note containing the user's account email address; ignored and not used.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored, except the model name, which is used only for this report."
  ],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart (no repository class, no configuration); its only content, the default schema, is written as {{schema}} in every SQL text.",
    "Shop.cs is translated into one entity file of the same name, holding Customer, Address and Order.",
    "Order is flattened to the columns of the table: the EF navigations Buyer and Payer become the foreign key columns BuyerCustomerId (int?) and PayerCustomerId (int), and the owned ShipTo becomes ShipTo_Street and ShipTo_City, so that Dapper matches the column names without any type map.",
    "The class Address is kept as a plain class (Street, City) to keep the class name; no query in this translation uses it.",
    "Customer.Label is kept as a getter-only computed property; it is not a column and Dapper ignores it.",
    "The data-annotation attributes (MaxLength, Precision, Owned) are dropped, because Dapper does not read them and the tables already exist.",
    "FindOrderBuyers: Buyer is an optional navigation, so EF Core uses a LEFT JOIN; orders without a buyer are returned with BuyerName NULL.",
    "FindOrdersPaidBy: Payer is a required navigation, so EF Core uses an INNER JOIN; a null name returns no rows in both versions, because Name is NOT NULL.",
    "FindOrdersShippedTo: EF Core turns a null city into ShipTo_City IS NULL; the SQL reproduces this with an explicit IS NULL branch.",
    "FindCustomerLabels: Label is not mapped, so EF Core evaluates it on the client, where a null City concatenates as an empty string; the SQL uses CONCAT, which treats NULL the same way.",
    "The parameters name and city are declared as string? so that a null argument compiles without warning; they are still strings with the names of the source.",
    "Every query returns List<dynamic> whose columns carry the names of the members of the source projection (OrderId, BuyerName, Total, Street, CustomerId, Label).",
    "No ORDER BY is added, because the source queries have none; the row order is not defined in either version.",
    "Each static class is named after its method plus the suffix Query, because a C# member cannot have the name of its enclosing type.",
    "The implicit usings System.Collections.Generic and System.Linq are also written explicitly in the query files; the duplicate causes only a hidden diagnostic."
  ]
}
```