FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

// Table [{{schema}}].[Customers]
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed in memory, has no setter and no column: Dapper never maps it.
    public string Label => Name + " (" + City + ")";
}

// Not a table: the owned address of an order. Its values live in the columns
// [ShipTo_Street] and [ShipTo_City] of [{{schema}}].[Orders]; a query that fills this class
// has to alias them (SELECT [ShipTo_Street] AS [Street], [ShipTo_City] AS [City]).
public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}

// Table [{{schema}}].[Orders]
public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    public string? ShipTo_Street { get; set; }

    public string? ShipTo_City { get; set; }

    // The members below read no column. Dapper has no navigation mapping; they stay null
    // unless a multi-mapping query (Query<Order, Customer, ...>) assigns them.
    public Customer? Buyer { get; set; }

    public Customer? Payer { get; set; }

    public Address? ShipTo { get; set; }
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
    "A system-reminder block attached by the interface containing the e-mail address of the user's account; it was ignored and not used in the translation.",
    "Environment information in the system prompt (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "ShopContext.cs has no counterpart in Dapper (the answer may contain no repository class and no configuration), so no file is emitted for it; its default schema is written as the schema placeholder in the SQL text of the query instead.",
    "EF Core compares c.City == city with C# null semantics: a null value of city yields WHERE City IS NULL. The SQL reproduces this with OR (City IS NULL AND @city IS NULL), and the parameter is declared as string? so that null can be passed.",
    "The source query has no ORDER BY, so the translation adds none; the order of the rows is whatever the server returns in both cases.",
    "The static class is named FindCustomersInCityQuery, because a C# class cannot contain a method with its own name; the method is named FindCustomersInCity as required.",
    "The query returns List<dynamic> whose rows have the members CustomerId (int) and Name (string), named after the members of the anonymous projection of the source.",
    "The string parameter is sent by Dapper as nvarchar(4000) rather than nvarchar(50) as EF Core does; for an equality comparison with an nvarchar(50) column this returns the same rows.",
    "Order carries one property per column, named after the columns EF Core maps by convention: BuyerCustomerId (int?), PayerCustomerId (int), ShipTo_Street and ShipTo_City. With MatchNamesWithUnderscores set to false, Dapper matches these names exactly.",
    "The navigation properties Buyer, Payer and ShipTo are kept under their names but read no column; Payer and ShipTo are declared nullable because Dapper does not fill them unless a multi-mapping query does.",
    "The class Address is kept as a plain class although it is not a table; its values live in the ShipTo_ columns of Orders and need column aliases to be mapped onto it.",
    "Customer.Label is kept as a getter-only computed property; like in EF Core it is not mapped to a column, and Dapper ignores it because it has no setter.",
    "The EF Core and data-annotation attributes (Owned, Precision, MaxLength) are dropped, because Dapper does not read them and the tables already exist.",
    "The command timeout is not set in the code, since the caller supplies the environment and the translation must not configure it."
  ]
}
```