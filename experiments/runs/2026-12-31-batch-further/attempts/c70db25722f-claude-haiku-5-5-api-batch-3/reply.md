FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], c.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[BuyerCustomerId]
            ORDER BY o.[OrderId]
            """;
        return connection.Query<dynamic>(sql).ToList();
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
            SELECT o.[OrderId] AS [OrderId], o.[Total] AS [Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.[CustomerId] = o.[PayerCustomerId]
            WHERE p.[Name] = @name
            ORDER BY o.[OrderId]
            """;
        return connection.Query<dynamic>(sql, new { name }).ToList();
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
            SELECT o.[OrderId] AS [OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city
            ORDER BY o.[OrderId]
            """;
        return connection.Query<dynamic>(sql, new { city }).ToList();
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
            SELECT c.[CustomerId] AS [CustomerId],
                   CONCAT(c.[Name], N' (', c.[City], N')') AS [Label]
            FROM [{{schema}}].[Customers] AS c
            ORDER BY c.[CustomerId]
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart (Dapper has no context, and no configuration or repository is to be produced), so no file was written for it. Its schema role is carried by the {{schema}} placeholder written into the table attributes and SQL texts.",
    "Shop.cs is translated into Customer.cs and Order.cs. The Address class is not written as a separate file: the owned type's columns ShipTo_Street and ShipTo_City are flattened into Order as plain properties, because Dapper maps columns by name and no query returns an Address object.",
    "Customer.Label is a computed C# property with no column. It is not an entity property; its expression Name + ' (' + City + ')' is translated into SQL in FindCustomerLabels.",
    "Label is translated with CONCAT, which treats a NULL City as an empty string, matching the C# semantics of string concatenation. I am not certain whether EF Core 10 translates this particular '+' chain with NULL-propagating '+' (which would yield NULL for customers with a NULL City) or with CONCAT; if EF yields NULL, the Label column for such customers would differ.",
    "FindOrderBuyers uses a LEFT JOIN on BuyerCustomerId, because Buyer is an optional navigation; BuyerName is NULL when there is no buyer.",
    "FindOrdersPaidBy uses an INNER JOIN on PayerCustomerId, because Payer is required and the column is NOT NULL with a foreign key, so the join matches every order and the result equals a LEFT JOIN.",
    "FindOrdersShippedTo compares ShipTo_City with @city directly. The owned type is required, and its columns are nullable without a presence check, so no extra condition is needed.",
    "String comparison uses the database collation SQL_Latin1_General_CP1_CI_AS, as EF Core does; the C# comparison in the source is not replicated in code.",
    "A non-null string parameter is assumed, as the signature declares string, so the = comparison behaves as EF's translation for a NOT NULL column.",
    "ORDER BY on the key column (OrderId or CustomerId) is added to every query, because the source has no ordering and EF's natural order is not guaranteed; this makes the row order deterministic.",
    "Each query method returns List<dynamic> built with connection.Query<dynamic>(...).ToList(), since every source query returns a projection. Projection member names are the column aliases (OrderId, BuyerName, Total, Street, CustomerId, Label).",
    "Query class names are FindOrderBuyersQuery and so on, because a C# class cannot share its name with the method it contains.",
    "The Table attribute with Schema = '{{schema}}' is used for the entity classes; Dapper does not read it, and it documents the table mapping.",
    "Dapper's default settings are assumed: buffered queries, no type handler, and no underscore matching; the underscore property names ShipTo_Street and ShipTo_City match the columns exactly.",
    "The Total column is DECIMAL(10,2) and is read as a decimal by Dapper, as EF reads it."
  ]
}
```