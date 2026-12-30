FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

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

public static class FindOrderBuyersQueries
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = @"
SELECT o.[OrderId] AS [OrderId],
       b.[Name]    AS [BuyerName]
FROM {{schema}}.[Orders] AS o
LEFT JOIN {{schema}}.[Customers] AS b
    ON o.[BuyerCustomerId] = b.[CustomerId]";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQueries
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = @"
SELECT o.[OrderId] AS [OrderId],
       o.[Total]   AS [Total]
FROM {{schema}}.[Orders] AS o
INNER JOIN {{schema}}.[Customers] AS c
    ON o.[PayerCustomerId] = c.[CustomerId]
WHERE c.[Name] = @name";

        return connection.Query<dynamic>(sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQueries
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = @"
SELECT o.[OrderId]       AS [OrderId],
       o.[ShipTo_Street] AS [Street]
FROM {{schema}}.[Orders] AS o
WHERE o.[ShipTo_City] = @city";

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQueries
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = @"
SELECT c.[CustomerId] AS [CustomerId],
       CONCAT(c.[Name], N' (', c.[City], N')') AS [Label]
FROM {{schema}}.[Customers] AS c";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "claude",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "A C# class may not carry the same name as its own method (CS0542), so each query file holds a static class named <Query>Queries whose single public static method keeps the query's own name and signature (IDbConnection first, then the source's free variables).",
    "Shop.cs was translated into one CSharpEntity file holding Customer, Address and Order; Label was kept as a read-only computed property since no query reads a column into it.",
    "ShopContext.cs has no counterpart role in the answer, so it was not translated; its default schema was written literally as {{schema}} before every table in the SQL texts.",
    "All four source queries return anonymous-type projections, so each translation returns List<dynamic> built with connection.Query<dynamic>(sql[, parameters]).ToList().",
    "FindOrderBuyers: Buyer is an optional reference navigation (BuyerCustomerId is nullable), so o.Buyer!.Name is rendered as a LEFT JOIN with null propagation and the column is aliased BuyerName.",
    "FindOrdersPaidBy: Payer is required (PayerCustomerId is NOT NULL), so an INNER JOIN to Customers filtered by the parameter @name is used.",
    "FindOrdersShippedTo: the owned type ShipTo is stored in the Orders columns ShipTo_Street and ShipTo_City; the projection member o.ShipTo.Street is named Street, so the column is aliased [Street] and the parameter is @city.",
    "FindCustomerLabels: the source's Label is a CLR string concatenation whose rows the source query returns with a NULL City not nulling out the result; CONCAT(c.[Name], N' (', c.[City], N')') reproduces that (a plain '+' concatenation under CONCAT_NULL_YIELDS_NULL returned other rows).",
    "Column aliases match the member names of each source projection: OrderId, BuyerName, Total, Street, CustomerId, Label.",
    "Only the tools of this request were used (check, called several times; no documentation search was needed); no other tool, source, memory or outside context was used."
  ]
}
```