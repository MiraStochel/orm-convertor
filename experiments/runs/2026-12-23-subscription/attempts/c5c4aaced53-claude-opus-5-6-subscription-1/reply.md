FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
            FROM {{schema}}.Orders AS o
            LEFT JOIN {{schema}}.Customers AS b ON b.CustomerId = o.BuyerCustomerId";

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
        const string sql = @"
            SELECT o.OrderId AS OrderId, o.Total AS Total
            FROM {{schema}}.Orders AS o
            INNER JOIN {{schema}}.Customers AS p ON p.CustomerId = o.PayerCustomerId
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = @"
            SELECT o.OrderId AS OrderId, o.ShipTo_Street AS Street
            FROM {{schema}}.Orders AS o
            WHERE o.ShipTo_City = @city OR (@city IS NULL AND o.ShipTo_City IS NULL)";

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
            SELECT c.CustomerId AS CustomerId,
                   c.Name + N' (' + COALESCE(c.City, N'') + N')' AS Label
            FROM {{schema}}.Customers AS c";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address in a system reminder; it was not used in the translation.",
    "The interface supplied system instructions and environment information (agent identity, a note on time estimates, working directory, platform, shell, OS version, file-handling guidance, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart: its only configuration, the default schema, is written into every SQL text as the schema of the table.",
    "Order is flattened to the columns of its table: the navigations Buyer and Payer become BuyerCustomerId (nullable) and PayerCustomerId, and the owned ShipTo becomes ShipTo_Street and ShipTo_City. The owned class Address has no table of its own and is omitted.",
    "Customer.Label is a computed, getter-only property without a column, so it is omitted from the entity class and computed in the SQL of FindCustomerLabels.",
    "In C# string concatenation a null City counts as an empty string, so the SQL uses COALESCE(c.City, N'') and a customer without a city gets a label such as 'Name ()'.",
    "Buyer is optional, so FindOrderBuyers uses a LEFT JOIN and returns a null BuyerName for orders without a buyer; Payer is required, so FindOrdersPaidBy uses an INNER JOIN.",
    "Entity Framework Core compares with C# null semantics: a null city matches the orders whose ShipTo_City is NULL, and the SQL reproduces this. Customers.Name is NOT NULL, so a null name matches no row and needs no extra condition.",
    "The parameters name and city are declared as string? so that a null argument is accepted without a warning.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method of its own name; the file names are those of the input.",
    "The source queries have no ordering, so none is added and the row order is unspecified."
  ]
}
```