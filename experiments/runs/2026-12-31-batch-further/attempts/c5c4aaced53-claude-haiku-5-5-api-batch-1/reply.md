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

public static class FindOrderBuyers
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

public static class FindOrdersPaidBy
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

public static class FindOrdersShippedTo
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = @"
            SELECT o.OrderId AS OrderId, o.ShipTo_Street AS Street
            FROM [{{schema}}].[Orders] AS o
            WHERE o.ShipTo_City = @city";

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

public static class FindCustomerLabels
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId AS CustomerId, c.Name + N' (' + c.City + N')' AS Label
            FROM [{{schema}}].[Customers] AS c";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart: it holds only the constructor, the two DbSet properties and HasDefaultSchema. It is not translated, so no file is emitted for it; the schema {{schema}} is written in each SQL text instead, as [{{schema}}].[Table].",
    "Customer.Label is a computed property with no setter and no column, so it is omitted from the entity class. Its expression Name + \" (\" + City + \")\" is inlined in the SQL of FindCustomerLabels as N' (' and N')' concatenation with the plain + operator. This assumes EF Core translates the string concatenation to plain +, so a NULL City gives a NULL Label; if EF compensates for nulls, the result differs for customers without a City.",
    "The [Owned] Address is kept as a plain class with Street and City, not mapped by any query. Order carries the owned columns flat as ShipTo_Street and ShipTo_City, read directly from the Orders table.",
    "The navigations Buyer, Payer and ShipTo are replaced in Order by the foreign key columns BuyerCustomerId (int?, nullable as in the table) and PayerCustomerId (int). No query returns an Order entity, so the entity is used only as a column shape.",
    "Buyer is optional, so FindOrderBuyers uses a LEFT JOIN and BuyerName is NULL for orders without a buyer. Payer is required, so FindOrdersPaidBy uses an INNER JOIN.",
    "The equality o.Payer.Name == name is translated as p.Name = @name, with the case-insensitive collation SQL_Latin1_General_CP1_CI_AS of the database. Name is NOT NULL, so a null parameter matches no rows in either form.",
    "The projection o.ShipTo.Street is read as the column ShipTo_Street under the alias Street. The filter o.ShipTo.City == city is read as ShipTo_City = @city.",
    "No ORDER BY is added to any query, because the source queries have no ordering. The row order of the results is therefore unspecified, and the comparison is assumed to be order-insensitive.",
    "Every query returns List<dynamic> built with connection.Query(sql[, new { param }]).ToList(), because each source query returns an anonymous projection. Dynamic keys are the aliases given in the SQL, which match the member names of the source projections.",
    "Each query file carries the using directives System.Collections.Generic, System.Data, System.Linq and Dapper, as in the example. The entity file has no using directives, since it uses no types outside the implicit usings.",
    "The file names are kept from the input, with the role extension .cs. Each query method has the name of its file, without the .query suffix, as the task specifies.",
    "Non-nullable reference properties of the entity classes are initialised with null! as in the input, so that the entity file compiles without nullable warnings."
  ]
}
```