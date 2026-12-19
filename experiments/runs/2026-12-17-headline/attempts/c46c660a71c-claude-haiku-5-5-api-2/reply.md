FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}
```

FILE: Address.cs | CSharpEntity
```csharp
namespace Shop;

public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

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
            WHERE ([c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL))
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Customer maps to table [{{schema}}].[Customers] with the columns CustomerId, Name and City; the entity class has only these three mapped properties.",
    "Customer.Label is a get-only computed property that EF Core does not map to a column, so it is omitted from the entity class.",
    "Order maps to table [{{schema}}].[Orders]. The Buyer and Payer navigations are not columns; they are represented by BuyerCustomerId and PayerCustomerId, which are the foreign-key columns.",
    "Dapper does not map navigation properties or owned types. The owned type Address (columns ShipTo_Street and ShipTo_City) is therefore flattened into Order as ShipTo_Street and ShipTo_City, keeping the underscore spelling of the columns so that Dapper's name matching works. Address is kept as a plain class with Street and City, and is not used by the query.",
    "BuyerCustomerId is nullable (int?) because the column is NULL-able; PayerCustomerId is non-nullable because the column is NOT NULL. Total is decimal, matching DECIMAL(10,2).",
    "ShopContext.cs has no Dapper counterpart: it only declares the DbSets and the default schema, which are carried by the entity classes and by the schema in the SQL text. No file is produced for it, since the task forbids repository or configuration classes.",
    "The EF Core query c.City == city is translated as an explicit SQL comparison. EF Core's null semantics match rows where City is NULL when city is null, so the SQL uses (City = @city OR (City IS NULL AND @city IS NULL)) to reproduce that behaviour for both null and non-null values.",
    "The parameter city is declared as string? so that a null value, which the EF Core query accepts, can be passed.",
    "The query has no ORDER BY, because the EF Core query has none; the row order is therefore unspecified, as in the source. Rows are compared as sets in practice, and the clustered primary key on CustomerId is the likely natural order.",
    "The projection is returned as List<dynamic>, with the keys CustomerId and Name, as the spec requires for an anonymous projection.",
    "The query method does not open, close or dispose the connection; it uses the open connection it is given.",
    "The placeholder {{schema}} is written in the SQL text of the query as the schema of the table [Customers]; it is not replaced by the translation itself.",
    "The query class is named FindCustomersInCityQuery, because a class cannot have the same name as a member it contains; the method is named FindCustomersInCity as required."
  ]
}
```