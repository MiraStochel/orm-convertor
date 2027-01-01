FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
            SELECT o.OrderId AS OrderId, b.Name AS BuyerName
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON b.CustomerId = o.BuyerCustomerId";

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
            SELECT o.OrderId AS OrderId, o.Total AS Total
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.CustomerId = o.PayerCustomerId
            WHERE p.Name = @name";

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
            SELECT o.OrderId AS OrderId, o.ShipTo_Street AS Street
            FROM [{{schema}}].[Orders] AS o
            WHERE (o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL))";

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
            SELECT c.CustomerId AS CustomerId, CONCAT(c.Name, N' (', c.City, N')') AS Label
            FROM [{{schema}}].[Customers] AS c";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no counterpart file: its DbContext, its DbSet properties and HasDefaultSchema are EF Core configuration; the schema is written into every SQL text as {{schema}} instead, and the rule against configuration files excludes a new file.",
    "The owned type Address is flattened: Order carries the columns ShipTo_Street and ShipTo_City directly, and no Address class is emitted.",
    "Navigation properties Buyer, Payer and ShipTo are replaced by their foreign key columns (BuyerCustomerId, PayerCustomerId) or by the owned columns, since Dapper maps only columns.",
    "Customer.Label is dropped from the entity because it is a computed property, not a column, and entity properties must have a setter. Its value is computed in SQL in FindCustomerLabels as CONCAT(Name, N' (', City, N')'), which reproduces C# string concatenation, where a null City contributes an empty string.",
    "EF Core evaluates the getter-only Label expression on the client in the projection; the translation assumes that this is what the source returns.",
    "Data annotations ([Key], [Table], [MaxLength], [Precision], [Owned]) are dropped; Dapper needs none, and the schema is written into the SQL text.",
    "Non-nullable reference properties of the entities are initialised with null! as in the input, to avoid nullable warnings.",
    "Each query class is named with a Query suffix (for example FindOrderBuyersQuery) because a class cannot share the name of its method; the method names are as the input gives them.",
    "Each query method returns List<dynamic>, because every query returns a projection; column aliases equal the member names of the source anonymous types (OrderId, BuyerName, Total, Street, CustomerId, Label).",
    "FindOrderBuyers: the Buyer navigation is optional, so the join is a LEFT JOIN and BuyerName is null for orders without a buyer.",
    "FindOrdersPaidBy: the Payer navigation is required, so the join is an INNER JOIN; Customers.Name is NOT NULL, so plain equality is used, with the database collation SQL_Latin1_General_CP1_CI_AS deciding the comparison as in EF Core.",
    "FindOrdersShippedTo: ShipTo_City is nullable, so the comparison is null-safe, as EF Core's null semantics make it: when city is null, rows with a null ShipTo_City match.",
    "No ORDER BY is added, because the source queries have none; row order is unspecified on both sides.",
    "Table names are written in square brackets around the schema placeholder; the placeholder is replaced by the real schema.",
    "Parameters are non-nullable string, as the specification states; a null value passed by the caller is handled by the SQL as described above.",
    "Dapper returns SQL NULL as null in dynamic rows, and decimal(10,2) as decimal, which matches the EF Core results."
  ]
}
```