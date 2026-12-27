FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed in C#, not a column.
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

    // The address is stored in the columns ShipTo_Street and ShipTo_City;
    // Dapper fills ShipTo through these two properties.
    public string? ShipTo_Street
    {
        get => ShipTo.Street;
        set => ShipTo.Street = value;
    }

    public string? ShipTo_City
    {
        get => ShipTo.City;
        set => ShipTo.City = value;
    }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = new();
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
        // As in EF Core, a null city finds the customers whose City is NULL.
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city
                OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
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
    "The user's email address, attached automatically by Claude Code; ignored, value not repeated here",
    "The interface's system prompt with general agent instructions and a description of the environment (working directory, platform, shell, operating system, date, model name); ignored except for the model name in this report"
  ],
  "assumptions": [
    "city can be null, and the options passed to ShopContext do not enable UseRelationalNulls. EF Core then returns the customers whose City is NULL for a null city, so the SQL text adds OR ([c].[City] IS NULL AND @city IS NULL) and the method takes string? city.",
    "ShopContext has no counterpart in the translation: Dapper has no context, and the only setting of the class, the default schema, stands in the SQL text.",
    "Order gets the additional properties BuyerCustomerId, PayerCustomerId, ShipTo_Street and ShipTo_City, because Dapper matches columns to properties by name. In the source, the first two are shadow foreign keys and the other two are the columns of the owned type Address.",
    "ShipTo_Street and ShipTo_City read and write the Address object in ShipTo. ShipTo starts as an empty Address instead of null, because EF Core always creates this required owned object when it loads an order.",
    "Buyer and Payer are kept as properties, but Dapper does not fill them on its own. No query of the input reads Orders.",
    "Customer.Label stays a computed property without a setter, because EF Core does not map it and the table has no such column.",
    "The attributes MaxLength, Precision and Owned are left out: Dapper reads none of them, the tables already exist, and Precision and Owned come from a package the build does not reference.",
    "The source query has no OrderBy, so the SQL text has no ORDER BY and the row order is unspecified in both versions.",
    "The query class is named FindCustomersInCityQuery, because a C# class cannot contain a method with its own name."
  ]
}
```