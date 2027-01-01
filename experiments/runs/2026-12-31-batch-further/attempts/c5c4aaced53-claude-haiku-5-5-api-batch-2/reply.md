FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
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
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs is not translated: Dapper has no DbContext, and its HasDefaultSchema is realised by writing {{schema}} in every table reference of the SQL texts.",
    "Entity properties are only the columns of the tables. Navigation properties Buyer and Payer are replaced by the foreign key columns BuyerCustomerId and PayerCustomerId; the computed property Label is not a column and is computed in SQL in FindCustomerLabels.",
    "Attributes (Key, MaxLength, Precision, Owned, Table, PrimaryKey) are dropped because Dapper does not use them.",
    "The owned type Address is kept as a plain class with Street and City. Dapper does not map nested objects, so the Order entity carries the owned columns flat as ShipTo_Street and ShipTo_City, named after the columns.",
    "Output of every query is List<dynamic>, because every query returns a projection. Each query class is named <FileName without .query.cs>Query, with a method named as the file; file names are kept from the input and end in .cs.",
    "Table references use brackets around the schema and table names: [{{schema}}].[Table].",
    "FindOrderBuyers uses a LEFT JOIN, because Buyer is optional (BuyerCustomerId is NULL-able) and EF Core keeps orders without a buyer with a NULL BuyerName.",
    "FindOrdersPaidBy uses an INNER JOIN, because Payer is required (PayerCustomerId is NOT NULL). The comparison is the SQL = under collation SQL_Latin1_General_CP1_CI_AS, as EF Core translates it.",
    "FindOrdersShippedTo uses a null-aware comparison, (ShipTo_City = @city OR (ShipTo_City IS NULL AND @city IS NULL)), to reproduce C# null semantics for a null city. For a non-null city it is equivalent to ShipTo_City = @city.",
    "The projection o.ShipTo.Street is named Street, as C# infers the member name of an anonymous type.",
    "FindCustomerLabels reproduces C# string concatenation: a NULL City contributes an empty string (CONCAT), so the label is 'Name ()' when City is NULL. Name is NOT NULL, so no NULL can arise from it.",
    "No ORDER BY is added, because the source queries have none; the row order is unspecified in both versions, so rows are compared as a set.",
    "Parameters are typed string as in the source and are passed through anonymous objects whose property names match the SQL parameter names (@name, @city).",
    "The methods take the connection as IDbConnection and do not open, commit or close it, as the caller supplies an open connection with no transaction."
  ]
}
```