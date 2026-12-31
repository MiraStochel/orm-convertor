FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? City { get; set; }

    [NotMapped]
    public string Label => Name + " (" + City + ")";
}

public class Address
{
    public string? Street { get; set; }
    public string? City { get; set; }
}

[Table("Orders", Schema = "{{schema}}")]
public class Order
{
    public int OrderId { get; set; }
    public decimal Total { get; set; }
    public int? BuyerCustomerId { get; set; }
    public int PayerCustomerId { get; set; }

    [NotMapped]
    public Customer? Buyer { get; set; }

    [NotMapped]
    public Customer Payer { get; set; } = null!;

    [NotMapped]
    public Address ShipTo { get; set; } = new();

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
            SELECT c.[CustomerId], c.[Name]
            FROM [{{schema}}].[Customers] AS c
            WHERE c.[City] = @city
               OR (c.[City] IS NULL AND @city IS NULL);
            """;

        return connection.Query<dynamic>(sql, new { city }, commandTimeout: 120).ToList();
    }
}
```
REPORT:
```json
{
  "model": "GPT-6 (Codex)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied developer instructions, a skills catalog, tool descriptions, sandbox permissions, approved command prefixes, and workspace metadata including the working directory, shell, date, and time zone. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The free variable city can be null. The SQL matches two nulls to preserve EF Core's default equality semantics.",
    "ShopContext.cs is replaced by the connection parameter and the SQL in the query file. Dapper requires no context class.",
    "The table attributes document the schema and table names. Dapper maps result columns by property name. The ShipTo_Street and ShipTo_City properties populate the owned Address, and the Buyer and Payer navigation properties require explicit loading if used.",
    "The interface identifies the model as GPT-6 without a more specific version."
  ]
}
```