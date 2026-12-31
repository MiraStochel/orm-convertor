FILE: Shop.cs | CSharpEntity

```csharp
namespace Shop;

/// <summary>
/// Maps the table [{{schema}}].[Customers]
/// (CustomerId INT, Name NVARCHAR(100), City NVARCHAR(50) NULL).
/// </summary>
public class Customer
{
    // [CustomerId] INT NOT NULL
    public int CustomerId { get; set; }

    // [Name] NVARCHAR(100) NOT NULL
    public string Name { get; set; } = null!;

    // [City] NVARCHAR(50) NULL
    public string? City { get; set; }

    // Computed member of the source model; not a column, Dapper ignores it.
    public string Label => Name + " (" + City + ")";
}

/// <summary>
/// Owned type of the source model. It has no table of its own: its properties are stored
/// in [{{schema}}].[Orders] as [ShipTo_Street] NVARCHAR(100) NULL and [ShipTo_City] NVARCHAR(50) NULL.
/// </summary>
public class Address
{
    // [ShipTo_Street] NVARCHAR(100) NULL
    public string? Street { get; set; }

    // [ShipTo_City] NVARCHAR(50) NULL
    public string? City { get; set; }
}

/// <summary>
/// Maps the table [{{schema}}].[Orders]
/// (OrderId INT, Total DECIMAL(10,2), BuyerCustomerId INT NULL, PayerCustomerId INT NOT NULL,
///  ShipTo_Street NVARCHAR(100) NULL, ShipTo_City NVARCHAR(50) NULL).
/// Reference and owned navigations keep the names of the source model and are stored in the columns
/// [BuyerCustomerId], [PayerCustomerId], [ShipTo_Street] and [ShipTo_City] respectively.
/// </summary>
public class Order
{
    // [OrderId] INT NOT NULL
    public int OrderId { get; set; }

    // [Total] DECIMAL(10,2) NOT NULL
    public decimal Total { get; set; }

    // Navigation to [{{schema}}].[Customers], stored in [BuyerCustomerId] INT NULL
    public Customer? Buyer { get; set; }

    // Navigation to [{{schema}}].[Customers], stored in [PayerCustomerId] INT NOT NULL
    public Customer Payer { get; set; } = null!;

    // Owned value, stored in [ShipTo_Street] and [ShipTo_City]
    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindCustomersInCity.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCity
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT [c].[CustomerId] AS [CustomerId], [c].[Name] AS [Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains exactly one query (FindCustomersInCity); only that query file is produced. Every other input statement was data-access scaffolding, not a query.",
    "ShopContext.cs has no Dapper counterpart: a DbContext, DbSet set and OnModelCreating have no equivalent in a Dapper translation, and the rules forbid configuration classes, repositories and connection strings. Its only relevant content - the default schema {{schema}} - is written literally as the schema of every table in the SQL text, entity documentation and the query.",
    "FindCustomersInCity projects an anonymous object with the members CustomerId and Name, so the Dapper method returns List<dynamic> whose rows carry the column names CustomerId and Name; the SELECT aliases the columns to exactly those names.",
    "The source query has no OrderBy, so the SQL has none either; SQL Server may return the rows in any order, exactly as the EF-generated query does.",
    "The free variable city is passed as the single Dapper parameter @city of type string. With a NULL city the predicate [City] = @city is unknown for every row, so no rows come back - the same result the EF translation gives.",
    "The entity classes keep the names and types of the input, including the get-only computed member Customer.Label (Dapper never reads it) and the owned type Address plus the Buyer/Payer/ShipTo navigations. No input query reads [{{schema}}].[Orders], so no functional column mapping for those navigations is required; the columns each of them maps to ([BuyerCustomerId], [PayerCustomerId], [ShipTo_Street], [ShipTo_City]) are documented in comments and XML documentation instead of being added as extra properties, so that no property name is invented or changed.",
    "Dapper runs with its defaults, so column names are matched case-insensitively and without underscore handling; the SELECT uses the exact column names of the tables.",
    "The build has no database driver package, so the query file only names IDbConnection and uses Dapper's generic Query<T> extension, and System/Data, System/Collections/Generic, System/Linq come from the file's usings or the caller's implicit usings."
  ]
}
```