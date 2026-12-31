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

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public class FindOrderBuyersRow
{
    public int OrderId { get; set; }

    public string? BuyerName { get; set; }
}

public static class FindOrderBuyers
{
    private const string Sql = @"
SELECT [o].[OrderId] AS [OrderId],
       [b].[Name] AS [BuyerName]
FROM {{schema}}.[Orders] AS [o]
LEFT JOIN {{schema}}.[Customers] AS [b] ON [o].[BuyerCustomerId] = [b].[CustomerId]";

    public static List<FindOrderBuyersRow> FindOrderBuyers(IDbConnection connection)
    {
        return connection.Query<FindOrderBuyersRow>(Sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public class FindOrdersPaidByRow
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }
}

public static class FindOrdersPaidBy
{
    private const string Sql = @"
SELECT [o].[OrderId] AS [OrderId],
       [o].[Total] AS [Total]
FROM {{schema}}.[Orders] AS [o]
INNER JOIN {{schema}}.[Customers] AS [c] ON [o].[PayerCustomerId] = [c].[CustomerId]
WHERE [c].[Name] = @name";

    public static List<FindOrdersPaidByRow> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        return connection.Query<FindOrdersPaidByRow>(Sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public class FindOrdersShippedToRow
{
    public int OrderId { get; set; }

    public string? Street { get; set; }
}

public static class FindOrdersShippedTo
{
    private const string Sql = @"
SELECT [o].[OrderId] AS [OrderId],
       [o].[ShipTo_Street] AS [Street]
FROM {{schema}}.[Orders] AS [o]
WHERE [o].[ShipTo_City] = @city";

    public static List<FindOrdersShippedToRow> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        return connection.Query<FindOrdersShippedToRow>(Sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public class FindCustomerLabelsRow
{
    public int CustomerId { get; set; }

    public string? Label { get; set; }
}

public static class FindCustomerLabels
{
    private const string Sql = @"
SELECT [c].[CustomerId] AS [CustomerId],
       [c].[Name] + N' (' + [c].[City] + N')' AS [Label]
FROM {{schema}}.[Customers] AS [c]";

    public static List<FindCustomerLabelsRow> FindCustomerLabels(IDbConnection connection)
    {
        return connection.Query<FindCustomerLabelsRow>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (Anthropic), stated from my own best knowledge of my identity",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs is DbContext configuration and the answer form allows only CSharpEntity and CSharpQuery files, and forbids configuration, connection strings and repositories; it is therefore not translated. The only thing it contributed - the default schema {{schema}} - is written explicitly in front of every table name in every SQL text.",
    "No mapping attributes or table annotations are used: Dapper does not read data-annotation attributes, so the table/column mapping is expressed entirely in the hand-written SQL. Shop.cs keeps the input's class and property names and shapes (Customer, owned Address, Order with Buyer/Payer/ShipTo) and only carries the mapped columns plus the navigations, since no query maps a whole entity.",
    "Customer.Label is not a column, so it is not kept as an entity property (entity properties are required to have a getter and a setter). It is computed in SQL in FindCustomerLabels and exposed by FindCustomerLabelsRow.Label.",
    "Label is computed with the T-SQL string + operator ([Name] + N' (' + [City] + N')'), assuming Entity Framework Core's SQL Server translation of Name + \" (\" + City + \")\" uses + and therefore SQL Server NULL propagation, so the label is NULL when City is NULL. The column is therefore typed string?.",
    "o.Buyer!.Name is treated as access through the optional reference navigation Buyer (BuyerCustomerId is nullable); the null-forgiving operator carries no node in an expression tree, so the SQL is a LEFT JOIN, and orders without a buyer yield a row with BuyerName = NULL, as EF Core does.",
    "o.Payer is a required reference navigation (PayerCustomerId is NOT NULL with a foreign key), so the SQL is an INNER JOIN to Customers filtered on Name = @name.",
    "The owned reference ShipTo is flattened, as EF Core does for owned types: the filter o.ShipTo.City = @city becomes [ShipTo_City] = @city and the projection o.ShipTo.Street becomes [ShipTo_Street] AS [Street], with no join.",
    "The source projections are anonymous types, so their row classes had to be named: FindOrderBuyersRow, FindOrdersPaidByRow, FindOrdersShippedToRow, FindCustomerLabelsRow. The member names are kept exactly as in the source projections (OrderId, BuyerName, Total, Street, CustomerId, Label) and are also used as SQL column aliases; types follow the columns (int, decimal for DECIMAL(10,2), string/string?).",
    "Nullable string projections (BuyerName, Street, Label) are declared string? so that NULL column values map to null under nullable reference types.",
    "No ORDER BY is added because no source query has one; row order is whatever SQL Server returns.",
    "String parameters are passed as .NET string values, which SqlClient sends as NVarChar parameters, matching the NVARCHAR columns and avoiding an implicit conversion on the column side.",
    "The documentation excerpts were part of this message and were the only documentation consulted; no excerpt changed the choices above except as noted for parameter passing and the Query<T> API."
  ]
}
```