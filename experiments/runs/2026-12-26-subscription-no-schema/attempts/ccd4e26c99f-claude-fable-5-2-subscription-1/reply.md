FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

// Table [{{schema}}].[Customers]: CustomerId (int, key), Name (nvarchar(100), not null), City (nvarchar(50), null).
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Not a column: computed from Name and City, exactly as in the source model.
    public string Label => Name + " (" + City + ")";
}

// Not a table: in the source this is an owned type whose values are stored in the columns
// ShipTo_Street and ShipTo_City of [{{schema}}].[Orders].
public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}

// Table [{{schema}}].[Orders]: OrderId (int, key), Total (decimal(10,2)),
// BuyerCustomerId (int, null), PayerCustomerId (int, not null),
// ShipTo_Street (nvarchar(100), null), ShipTo_City (nvarchar(50), null).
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
SELECT [o].[OrderId], [c].[Name] AS [BuyerName]
FROM [{{schema}}].[Orders] AS [o]
LEFT JOIN [{{schema}}].[Customers] AS [c] ON [o].[BuyerCustomerId] = [c].[CustomerId]";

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
SELECT [o].[OrderId], [o].[Total]
FROM [{{schema}}].[Orders] AS [o]
INNER JOIN [{{schema}}].[Customers] AS [c] ON [o].[PayerCustomerId] = [c].[CustomerId]
WHERE [c].[Name] = @name";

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
SELECT [o].[OrderId], [o].[ShipTo_Street] AS [Street]
FROM [{{schema}}].[Orders] AS [o]
WHERE [o].[ShipTo_City] = @city OR ([o].[ShipTo_City] IS NULL AND @city IS NULL)";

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
SELECT [c].[CustomerId], CONCAT([c].[Name], N' (', [c].[City], N')') AS [Label]
FROM [{{schema}}].[Customers] AS [c]";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached interface note containing the user's account email address; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, operating system, shell, current date, model name); ignored, except that the model name is used to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Table and column names follow the EF Core conventions for the given model: [{{schema}}].[Customers] (CustomerId, Name, City) and [{{schema}}].[Orders] (OrderId, Total, BuyerCustomerId, PayerCustomerId, ShipTo_Street, ShipTo_City).",
    "The shadow foreign keys are named after the navigation plus the principal key: BuyerCustomerId (nullable, so the Buyer navigation becomes a LEFT JOIN) and PayerCustomerId (required, so the Payer navigation becomes an INNER JOIN).",
    "The owned type Address is stored in the Orders table as the columns ShipTo_Street and ShipTo_City. The Order class carries these flattened columns and the foreign key columns instead of the navigation properties. The Address class is kept only as a plain class to preserve its name.",
    "Customer.Label has no setter, so EF Core does not map it to a column and evaluates it on the client. C# string concatenation treats a null City as an empty string, so the SQL uses CONCAT, which gives 'Name ()' rather than NULL when City is NULL. The get-only Label property is kept on the Customer class; Dapper ignores it when mapping.",
    "ShopContext.cs has no Dapper counterpart: it holds only the DbSet declarations and the default schema, and the task allows no configuration or repository class. Its schema is written into every SQL text as [{{schema}}].",
    "The source queries have no ORDER BY, so none is added; the SQL has the same shape as the SQL EF Core generates.",
    "For a null city, EF Core generates 'ShipTo_City IS NULL', so the FindOrdersShippedTo predicate is written null-safe. For a null name, EF Core returns no rows because Name is a non-nullable column, and the plain '=' comparison also returns no rows.",
    "The parameters name and city are declared as string? so that a null argument compiles without a warning; the runtime type is still System.String.",
    "Each query's static class is named <QueryName>Query, because a C# class cannot contain a method with its own name; the method has the name of the query file.",
    "The query files keep the input file names (for example FindOrderBuyers.query.cs). The explicit usings for System.Collections.Generic and System.Linq duplicate the caller's implicit usings harmlessly.",
    "No command timeout is set in the code; the caller's environment supplies it."
  ]
}
```