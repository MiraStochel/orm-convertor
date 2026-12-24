FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Not a column: computed in memory, as in the source.
    public string Label => Name + " (" + City + ")";
}

// Owned type of the source: its values live in the columns ShipTo_Street and ShipTo_City of the table Orders.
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

    // Navigation members of the source, kept by name; Dapper does not fill them from any column.
    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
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
        const string sql = @"
            SELECT o.[OrderId] AS [OrderId], c.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS c ON o.[BuyerCustomerId] = c.[CustomerId]";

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
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = @"
            SELECT o.[OrderId] AS [OrderId], o.[Total] AS [Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON o.[PayerCustomerId] = c.[CustomerId]
            WHERE c.[Name] = @name";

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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = @"
            SELECT o.[OrderId] AS [OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city OR (o.[ShipTo_City] IS NULL AND @city IS NULL)";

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
        const string sql = @"
            SELECT c.[CustomerId] AS [CustomerId],
                   c.[Name] + N' (' + COALESCE(c.[City], N'') + N')' AS [Label]
            FROM [{{schema}}].[Customers] AS c";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt with environment information (primary working directory, platform, shell, OS version, current date, model identity); it was ignored for the translation, apart from the model name reported here.",
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not used anywhere in the answer."
  ],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart (the task forbids repository and configuration classes), so no file is emitted for it; its only content, the default schema {{schema}}, is written into every SQL text.",
    "The query files keep the input names (e.g. FindOrderBuyers.query.cs). Each holds a static class named <Query>Query, because a C# method cannot have the name of its enclosing class, with one method named after the query.",
    "Order carries the columns that EF Core maps by convention as properties: BuyerCustomerId (int?), PayerCustomerId (int), ShipTo_Street and ShipTo_City. The navigation properties Buyer, Payer and ShipTo and the class Address are kept by name, but Dapper does not fill them.",
    "Customer.Label is kept as a getter-only computed property, as in the source, although the task describes entity properties as having a getter and a setter; it is not a column.",
    "The data annotations MaxLength, Precision and Owned are dropped, because Dapper does not use them and the tables already exist.",
    "FindOrderBuyers: EF Core translates the optional navigation o.Buyer to a LEFT JOIN, so orders without a buyer are returned with BuyerName NULL.",
    "FindOrdersPaidBy: the required navigation o.Payer becomes an INNER JOIN. For a null name EF Core returns no rows, because Name is not nullable, and so does the plain comparison c.Name = @name.",
    "FindOrdersShippedTo: EF Core applies C# null semantics, so a null city matches rows whose ShipTo_City is NULL; the SQL reproduces this with an explicit IS NULL branch.",
    "FindCustomerLabels: Label is not mapped, so EF Core evaluates it on the client, where a null City concatenates as an empty string; the SQL reproduces this with COALESCE(c.City, N'').",
    "The source queries have no ORDER BY, so none is added and the row order is unspecified.",
    "The parameters name and city are declared as non-nullable string, as the task states; Dapper sends them as NVARCHAR, which matches the column types.",
    "The schema placeholder is written in brackets, [{{schema}}], on the assumption that the real schema name contains no closing bracket."
  ]
}
```