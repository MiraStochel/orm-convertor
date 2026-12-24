FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// Maps [{{schema}}].[ShopCustomers]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

// Maps [{{schema}}].[ShopOrders]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Maps [{{schema}}].[ShopOrderLines]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

// Maps [{{schema}}].[ShopOrderLineAllocations]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

// Maps [{{schema}}].[ShopProducts]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    private const string Sql = """
        SELECT [s3].[CompanyId], [s3].[OrderId], [s3].[LineNumber], [s3].[Description], [s3].[ProductId], [s3].[Quantity], [s3].[UnitPrice]
        FROM (
            SELECT [s].[ProductId]
            FROM [{{schema}}].[ShopOrderLines] AS [s]
            GROUP BY [s].[ProductId]
        ) AS [s1]
        LEFT JOIN (
            SELECT [s2].[CompanyId], [s2].[OrderId], [s2].[LineNumber], [s2].[Description], [s2].[ProductId], [s2].[Quantity], [s2].[UnitPrice]
            FROM (
                SELECT [s0].[CompanyId], [s0].[OrderId], [s0].[LineNumber], [s0].[Description], [s0].[ProductId], [s0].[Quantity], [s0].[UnitPrice], ROW_NUMBER() OVER(PARTITION BY [s0].[ProductId] ORDER BY [s0].[UnitPrice] DESC, [s0].[CompanyId], [s0].[OrderId]) AS [row]
                FROM [{{schema}}].[ShopOrderLines] AS [s0]
            ) AS [s2]
            WHERE [s2].[row] <= 1
        ) AS [s3] ON [s1].[ProductId] = [s3].[ProductId]
        """;

    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    private const string Sql = """
        SELECT [s].[ProductId], [s].[IsDiscontinued], [s].[ProductName], [s].[Sku], [s].[UnitPrice]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[ProductName] LIKE @pattern
        """;

    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        return connection.Query<ShopProduct>(Sql, new { pattern }).ToList();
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
    "An automatically attached account context from the interface containing the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "An environment description from the interface (working directory, platform, shell, OS version, current date, model identity); it was ignored except for the model identity, which fills the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core and Dapper only.",
    "FindMostExpensiveLinePerProduct is declared void in the source; the translation returns List<ShopOrderLine>, the element type of the source's materialised list, as the task says both queries return rows of the entity class.",
    "FindMostExpensiveLinePerProduct reproduces the shape of the statement EF Core generates for GroupBy + ordered First(): the distinct ProductId groups LEFT JOINed to the ROW_NUMBER() <= 1 row of each partition, ordered by UnitPrice DESC, CompanyId, OrderId.",
    "The source ordering does not resolve ties between lines of the same product with equal UnitPrice, CompanyId and OrderId (LineNumber is not part of it). No extra tie-breaker was added, so in that case the row chosen is as arbitrary as in the source; mirroring the source statement is expected to make the server choose the same row.",
    "Neither source query orders its final result, so no ORDER BY was added; the order of the returned rows is as unspecified as in the source.",
    "FindProductsMatching keeps the client-side logic of the source unchanged: the guard tests the untrimmed text (null, whitespace-only or Length < 3 returns an empty list without touching the database), then the text is trimmed with String.Trim() and wrapped in '%'.",
    "LIKE wildcards in the text ('%', '_', '[') are not escaped, exactly as in the source.",
    "The pattern is passed as a Dapper string parameter (nvarchar(4000) up to 4000 characters, otherwise nvarchar(max)), which is how EF Core sends it.",
    "Each static class is named after its query with the suffix 'Query' (FindMostExpensiveLinePerProductQuery, FindProductsMatchingQuery), because C# does not allow a method to have the name of its enclosing type; the method names and parameter names are those of the source.",
    "The entity classes stay in one file, Shop.cs, as in the input, and the query files keep their input names.",
    "The EF mapping attributes ([Table], [Key], [PrimaryKey]) were dropped because Dapper does not read them and [PrimaryKey] belongs to the EF Core package, which is not referenced. The tables and the schema placeholder {{schema}} are written in the SQL texts and, for information only, in a comment above each entity class.",
    "Non-nullable string properties are initialised with null! to avoid nullable-reference warnings under nullable reference types; this keeps the source's default value (null) and does not affect the rows read.",
    "No command timeout, transaction or Dapper setting is set by the translation; the caller's environment applies."
  ]
}
```