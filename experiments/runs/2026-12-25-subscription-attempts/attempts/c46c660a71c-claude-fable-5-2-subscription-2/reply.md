FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed in memory, exactly as in the source; it is not a column and is never selected.
    public string Label => Name + " (" + City + ")";
}

// Owned type of the source: its values live in the columns ShipTo_Street and ShipTo_City of Orders.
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

    // Navigation members of the source. Dapper does not fill them from the columns of Orders;
    // they are kept for the caller (for example for multi-mapping).
    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query(sql, new { city }).ToList();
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
    "A system reminder attached by the interface containing the e-mail address of the user's account; it was ignored and is not used anywhere in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart file: the task allows no repository class and no configuration, so its only mapping information (the default schema {{schema}}) is carried by the schema-qualified table name in the SQL text.",
    "The three entity classes stay together in one file, Shop.cs, as in the input.",
    "Dapper 2.1.79 has no table or column mapping attributes, so the entity classes carry no annotations; the schema {{schema}} is written in the SQL text only.",
    "Customer.Label is kept as a getter-only computed property, as in the source, where EF Core does not map it; it is not a column and is not selected.",
    "Order exposes the columns of the Orders table as flat properties named after the columns (BuyerCustomerId, PayerCustomerId, ShipTo_Street, ShipTo_City), because Dapper maps by column name. The navigation members Buyer, Payer and ShipTo and the class Address are kept under their source names, but a single-type Dapper query does not fill them.",
    "The static class of the query is named FindCustomersInCityQuery, because C# does not allow a method to have the same name as its enclosing class; the method itself is named FindCustomersInCity.",
    "The parameter city is declared as string? so that a null argument compiles without warnings. EF Core translates c.City == city with C# null semantics (City IS NULL when city is null), and the SQL reproduces that with OR ([City] IS NULL AND @city IS NULL).",
    "The source query has no ORDER BY, so none is added; row order is whatever the server returns, as in the source.",
    "city is passed as a default Dapper string parameter (nvarchar, not truncated to 50 characters), so a value longer than the column never matches, as with EF Core.",
    "The rows are returned as List<dynamic> with the columns CustomerId (int) and Name (string), named after the members of the source projection.",
    "No command timeout is set in the code; the caller's environment governs it."
  ]
}
```