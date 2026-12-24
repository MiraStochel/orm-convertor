FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

// Maps [{{schema}}].[Customers]
public class Customer
{
    // INT NOT NULL, primary key
    public int CustomerId { get; set; }

    // NVARCHAR(100) NOT NULL
    public string Name { get; set; } = null!;

    // NVARCHAR(50) NULL
    public string? City { get; set; }

    // Computed in memory, not a column (Entity Framework Core did not map it either).
    public string Label => Name + " (" + City + ")";
}

// Value object of the owned address; it has no table of its own.
// Its values live in the columns [ShipTo_Street] and [ShipTo_City] of [{{schema}}].[Orders].
public class Address
{
    // NVARCHAR(100) NULL
    public string? Street { get; set; }

    // NVARCHAR(50) NULL
    public string? City { get; set; }
}

// Maps [{{schema}}].[Orders]
public class Order
{
    // INT NOT NULL, primary key
    public int OrderId { get; set; }

    // DECIMAL(10,2) NOT NULL
    public decimal Total { get; set; }

    // INT NULL, foreign key to [{{schema}}].[Customers] ([CustomerId]) - the optional Buyer
    public int? BuyerCustomerId { get; set; }

    // INT NOT NULL, foreign key to [{{schema}}].[Customers] ([CustomerId]) - the required Payer
    public int PayerCustomerId { get; set; }

    // NVARCHAR(100) NULL - Street of the owned ShipTo address
    public string? ShipTo_Street { get; set; }

    // NVARCHAR(50) NULL - City of the owned ShipTo address
    public string? ShipTo_City { get; set; }

    // Computed in memory from the two ShipTo_ columns, not a column itself.
    public Address ShipTo => new Address { Street = ShipTo_Street, City = ShipTo_City };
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
    "A system reminder attached by the interface that carries the e-mail address of the user's account; ignored and not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported above."
  ],
  "assumptions": [
    "ShopContext.cs has no counterpart in the translation: a DbContext is configuration, and the answer may hold only entity classes and query files. Its one piece of mapping information, the default schema, is carried by writing {{schema}} in the SQL text and in the comments of the entity classes.",
    "The three classes of Shop.cs stay together in one file Shop.cs, without the Entity Framework Core and data-annotation attributes ([Owned], [Precision], [MaxLength]); Dapper does not read them, and the column types are noted in comments.",
    "Customer.Label is kept as a getter-only computed property. It is not a column, Entity Framework Core did not map it, and Dapper does not populate it.",
    "Order is flattened to the columns of the Orders table. The navigations Buyer and Payer become the foreign-key properties BuyerCustomerId (int?) and PayerCustomerId (int), and the owned address becomes ShipTo_Street and ShipTo_City, spelled exactly as the columns because MatchNamesWithUnderscores is false.",
    "The class Address and the member name ShipTo are kept: Address is a plain value class without a table, and Order.ShipTo is a getter-only property computed from ShipTo_Street and ShipTo_City.",
    "The static class of the query is named FindCustomersInCityQuery, because C# does not allow a method to carry the name of its enclosing type; the method itself is named FindCustomersInCity.",
    "The parameter city is declared as string? and the SQL also matches rows whose City is NULL when city is null. This reproduces Entity Framework Core, which translates the comparison to IS NULL for a null parameter value; for a non-null value the predicate is [City] = @city.",
    "The query has no ORDER BY, as the source has none; the order of the rows is left to the server in both versions.",
    "The parameter is passed as a plain .NET string (nvarchar), so it is never truncated and is compared under the collation of the column, as in the source.",
    "The projection is returned as List<dynamic> with the columns CustomerId (int) and Name (string), named after the members of the source projection."
  ]
}
```