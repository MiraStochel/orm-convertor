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

FILE: Address.cs | CSharpEntity
```csharp
namespace Shop;

public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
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
            SELECT o.OrderId, b.Name AS BuyerName
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON b.CustomerId = o.BuyerCustomerId
            ORDER BY o.OrderId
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
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT o.OrderId, o.Total
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.CustomerId = o.PayerCustomerId
            WHERE p.Name = @name
            ORDER BY o.OrderId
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT o.OrderId, o.ShipTo_Street AS Street
            FROM [{{schema}}].[Orders] AS o
            WHERE (o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL))
            ORDER BY o.OrderId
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
            SELECT CustomerId, Name, City
            FROM [{{schema}}].[Customers]
            ORDER BY CustomerId
            """;

        List<Customer> customers = connection.Query<Customer>(sql).ToList();

        return customers
            .Select(c => (dynamic)new { c.CustomerId, Label = c.Name + " (" + c.City + ")" })
            .ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no counterpart file: its only content is the default schema, which the translation writes into every SQL text as [{{schema}}]. No repository, configuration or connection string is produced, as the rules require.",
    "Entity classes are plain: Customer (CustomerId, Name, City) and Order (OrderId, Total, BuyerCustomerId, PayerCustomerId, ShipTo_Street, ShipTo_City). Navigations are not mapped by Dapper. The owned Address is flattened into Order as ShipTo_Street and ShipTo_City, the column names, because Dapper maps flat columns; Address.cs is a plain class that no query uses.",
    "Customer has no Label member. Label is a computed getter-only property, not a column, so the entity does not carry it.",
    "The class holding each query method is named <Method>Query, because a C# member cannot have the name of its enclosing type. The method name equals the query file name, as the rules require.",
    "FindOrderBuyers: Buyer is optional, so the translation uses LEFT JOIN on BuyerCustomerId; BuyerName is NULL for an order without a buyer, as in EF Core. The projected names are OrderId and BuyerName.",
    "FindOrdersPaidBy: Payer is required, so the translation uses INNER JOIN on PayerCustomerId. name is a non-nullable string and Name is NOT NULL, so a plain equality matches EF Core's SQL. The projected names are OrderId and Total.",
    "FindOrdersShippedTo: the comparison of ShipTo_City with a nullable parameter follows EF Core's null semantics, so a null city matches rows whose ShipTo_City is NULL. The projected names are OrderId and Street (from ShipTo_Street).",
    "FindCustomerLabels: Label is not translated to SQL. EF Core evaluates the unmapped member on the client after it loads the Customer columns, so the translation loads CustomerId, Name and City and computes Label with C# string concatenation. A NULL City therefore gives the label 'Name ()', not NULL. This assumes EF Core performs client evaluation for this projection rather than failing.",
    "ORDER BY is added to every query (OrderId, or CustomerId for the customer query) to make the row order deterministic. The source queries have no ordering; the comparison assumes the source rows come in key order.",
    "Queries with a projection return List<dynamic>, built with Dapper's dynamic rows or with anonymous objects cast to dynamic. No Dapper type handler, type map or setting is changed, as the rules require.",
    "Dapper sends the string parameters with the default driver mapping (nvarchar). Comparisons use the database collation SQL_Latin1_General_CP1_CI_AS, as EF Core's SQL does.",
    "The SQL text uses the schema placeholder {{schema}} in every table reference, in the form [{{schema}}].[Table]."
  ]
}
```