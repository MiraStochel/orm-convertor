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

FILE: Address.cs | CSharpEntity
```csharp
namespace Shop;

public class Address
{
    public string? Street { get; set; }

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.OrderId, c.Name AS BuyerName
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.BuyerCustomerId
            """;

        return connection.Query(sql).ToList();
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
            """;

        return connection.Query(sql, new { name }).ToList();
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
            WHERE o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL)
            """;

        return connection.Query(sql, new { city }).ToList();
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
            SELECT c.CustomerId, CONCAT(c.Name, N' (', c.City, N')') AS Label
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow the EF Core convention of the DbSet property names: Customers and Orders, both in schema {{schema}}.",
    "Customer maps to Customers(CustomerId int identity primary key, Name nvarchar(100) not null, City nvarchar(50) null).",
    "Order maps to Orders(OrderId int identity primary key, Total decimal(10,2) not null, BuyerCustomerId int null, PayerCustomerId int not null, ShipTo_Street nvarchar(100) null, ShipTo_City nvarchar(50) null). BuyerCustomerId and PayerCustomerId are the shadow foreign keys EF Core creates for the navigations Buyer and Payer.",
    "Address is an owned type table-split into Orders, so its columns carry the navigation prefix ShipTo_ (ShipTo_Street, ShipTo_City).",
    "Customer.Label has a getter only and no backing field, so EF Core does not map it. FindCustomerLabels therefore evaluates Label on the client in EF Core, using C# concatenation semantics where a null City contributes an empty string. The SQL reproduces this with CONCAT, which also treats NULL as an empty string.",
    "FindOrderBuyers uses a LEFT JOIN because Buyer is optional, so orders without a buyer are returned with BuyerName null.",
    "FindOrdersPaidBy uses an INNER JOIN because Payer is required.",
    "FindOrdersShippedTo compares the nullable column ShipTo_City with the parameter city. The extra OR branch reproduces EF Core null semantics if city is null; for a non-null city it behaves as a plain equality.",
    "FindOrdersPaidBy compares the non-nullable Name column with a plain equality, as EF Core does.",
    "The ShopContext file (DbContext, DbSets, HasDefaultSchema) has no counterpart: Dapper has no context, and the rules forbid a repository class. Its only content that matters, the schema, is written into every table reference. No file is produced for it.",
    "Each query method returns List<dynamic> because every query is a projection. Member names of the dynamic rows are the projection member names: OrderId, BuyerName, Total, Street, CustomerId, Label.",
    "Each query class is named <Query>Query because a C# class cannot share its name with its own method, which is the query name.",
    "Entity classes are plain: the Table attributes (with the schema placeholder) were added for documentation, and the Precision, MaxLength and Owned attributes and the Label property were dropped. Address is kept as a class for the owned type, but Order is flattened to the ShipTo_ columns because Dapper cannot fill nested owned objects, and no query reads through Address.",
    "The queries have no ORDER BY, as in the source, so row order is not defined and the caller must compare rows as sets or in the order SQL Server returns.",
    "Parameters are passed as anonymous objects with the source names name and city; both are non-null strings in the signatures."
  ]
}
```