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

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    public string? ShipTo_Street { get; set; }

    public string? ShipTo_City { get; set; }
}
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        // As in EF Core, a null city matches the customers whose City is NULL.
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).AsList();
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
    "System prompt of the Claude Agent SDK: environment details (working directory, operating system, shell, date, model name) and general working instructions. Only the model name was used, for this report.",
    "Account context attached by Claude Code: the user's e-mail address. Not used, and not repeated here."
  ],
  "assumptions": [
    "The parameter city may be null, so its type is string?. For a null city EF Core returns the customers whose City is NULL, and the second half of the WHERE condition does the same.",
    "The source query has no OrderBy, so the SQL has no ORDER BY and the rows come in no defined order.",
    "Order carries the columns BuyerCustomerId, PayerCustomerId, ShipTo_Street and ShipTo_City in place of Buyer, Payer and ShipTo, because Dapper fills a property from the column of the same name and has no navigations or owned types.",
    "Address is kept because the input has the class, but nothing in the translation fills it: its two columns are read by Order.ShipTo_Street and Order.ShipTo_City.",
    "Customer.Label stays a computed property without a setter. It is not a column: EF Core does not map it, and Dapper does not fill it.",
    "ShopContext.cs has no counterpart, because Dapper needs no context. Its only setting, the default schema, is written into the SQL text.",
    "The attributes MaxLength, Precision and Owned are left out, because Dapper does not use them.",
    "The static class is named FindCustomersInCityQuery, because a C# class cannot contain a method with its own name."
  ]
}
```