FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

// Table [{{schema}}].[Customers]
public class Customer
{
    // INT NOT NULL, primary key
    public int CustomerId { get; set; }

    // NVARCHAR(100) NOT NULL
    public string Name { get; set; } = null!;

    // NVARCHAR(50) NULL
    public string? City { get; set; }

    // Computed in memory, no column behind it (the source model does not map it either).
    public string Label => Name + " (" + City + ")";
}

// Owned type of the source model: it has no table of its own, its values live in the
// columns [ShipTo_Street] and [ShipTo_City] of [{{schema}}].[Orders].
public class Address
{
    // NVARCHAR(100) NULL, column [ShipTo_Street]
    public string? Street { get; set; }

    // NVARCHAR(50) NULL, column [ShipTo_City]
    public string? City { get; set; }
}

// Table [{{schema}}].[Orders]
public class Order
{
    // INT NOT NULL, primary key
    public int OrderId { get; set; }

    // DECIMAL(10,2) NOT NULL
    public decimal Total { get; set; }

    // INT NULL, foreign key to [{{schema}}].[Customers] ([CustomerId])
    public int? BuyerCustomerId { get; set; }

    // INT NOT NULL, foreign key to [{{schema}}].[Customers] ([CustomerId])
    public int PayerCustomerId { get; set; }

    // NVARCHAR(100) NULL
    public string? ShipTo_Street { get; set; }

    // NVARCHAR(50) NULL
    public string? ShipTo_City { get; set; }

    // Object references of the source model. They read no column by themselves;
    // a query fills them through Dapper multi-mapping when it needs them.
    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = @"
SELECT [c].[CustomerId], [c].[Name]
FROM [{{schema}}].[Customers] AS [c]
WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)";

        return connection.Query<dynamic>(sql, new { city }).ToList();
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
    "A system reminder attached by the interface with the email address of the user's account - ignored, not used in the translation",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date) - ignored, not used in the translation",
    "System instructions of the interface naming the model and its agent framework - used only to fill in the field \"model\" of this report"
  ],
  "assumptions": [
    "ShopContext.cs has no counterpart in Dapper and the task forbids repository and configuration classes, so no file is produced for it; its content (table names Customers and Orders, default schema {{schema}}) is carried by the SQL text and by comments in the entity file.",
    "The three entity classes stay together in one file Shop.cs, as in the input.",
    "The EF Core attributes [Owned] and [Precision], and [MaxLength], are removed because Dapper does not read them and the first two would need a package that is not referenced; lengths and precision are stated in comments.",
    "Customer.Label is kept as a getter-only computed property. EF Core does not map it and no column Label exists, so Dapper never reads or writes it; it is the one property without a setter.",
    "Order gets the column-named properties BuyerCustomerId (int?), PayerCustomerId (int), ShipTo_Street and ShipTo_City, which in the source are shadow foreign keys and owned-type columns, so that Dapper can map every column of [Orders] by name. The source properties Buyer, Payer and ShipTo and the class Address are kept under their names as plain object references that read no column by themselves.",
    "The static class holding the query is named FindCustomersInCityQuery, because C# does not allow a method to carry the name of its enclosing type (CS0542); the method is named FindCustomersInCity as required.",
    "The parameter city is declared as string? and the WHERE clause also matches rows with City IS NULL when city is null. EF Core translates c.City == city with C# null semantics (it emits IS NULL for a null parameter value), so a null argument returns the customers without a city in both versions.",
    "The source query has no ORDER BY, so none is added; the order of the rows is undefined in both versions and the caller is assumed to compare them without regard to order (both versions scan the same table through its clustered primary key).",
    "Dapper sends the string parameter as NVARCHAR(4000) and EF Core as NVARCHAR(50); the comparison with the NVARCHAR(50) column gives the same result under the given collation.",
    "The query returns List<dynamic> with the columns CustomerId (int) and Name (string), named after the members of the source projection."
  ]
}
```