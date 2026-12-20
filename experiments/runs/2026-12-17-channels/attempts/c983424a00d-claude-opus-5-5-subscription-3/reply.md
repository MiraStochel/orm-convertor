FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
SELECT r.[CompanyId], r.[OrderId], r.[LineNumber], r.[ProductId], r.[Description], r.[Quantity], r.[UnitPrice]
FROM (
    SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice],
           ROW_NUMBER() OVER (
               PARTITION BY ol.[ProductId]
               ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId] ASC, ol.[OrderId] ASC, ol.[LineNumber] ASC
           ) AS [rn]
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS r
WHERE r.[rn] = 1
ORDER BY r.[ProductId];";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        const string sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[ProductName] LIKE @pattern;";

        var args = new
        {
            pattern = new DbString
            {
                Value = pattern,
                IsAnsi = false,
                IsFixedLength = false,
                Length = pattern.Length <= 4000 ? 4000 : -1
            }
        };

        return connection.Query<ShopProduct>(sql, args).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a 'userEmail' context item (the user's email address) and an environment description (working directory, platform, OS, shell). Both were ignored for the translation; the email value is not repeated here because it is private."
  ],
  "assumptions": [
    "Query method names are kept as in the source (FindMostExpensiveLinePerProduct, FindProductsMatching). Each method sits in a static class named after the query plus the suffix 'Query', because a class cannot contain a member with its own name.",
    "FindMostExpensiveLinePerProduct returns List<ShopOrderLine>. The source method is void, but it materializes ShopOrderLine entities, and the task says both queries return rows of the entity class.",
    "GroupBy(...).Select(g => g.OrderByDescending(...).ThenBy(...).First()) is translated as EF Core does it: ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId, OrderId) and keeping row 1. Every group has at least one row, so the EF LEFT JOIN with distinct ProductIds adds no null rows.",
    "LineNumber ASC was added as a final tie-breaker in the ROW_NUMBER ordering. Without it, the source picks an arbitrary row when two lines of the same product have the same UnitPrice, CompanyId and OrderId. The tie-breaker gives one of the rows the source could legitimately return and makes repeated runs deterministic.",
    "An ORDER BY ProductId was added to the outer query for stable output. The source specifies no row order, so the set of rows is unchanged.",
    "FindProductsMatching keeps the C# guard exactly as in the source: it returns an empty list when the text is null, empty or whitespace, or when the untrimmed length is below 3. The pattern is '%' + trimmed text + '%'. LIKE wildcards inside the text are not escaped, which matches EF.Functions.Like with a raw pattern.",
    "The LIKE pattern is sent as a Unicode (nvarchar) parameter, matching the nvarchar column ProductName and EF's parameter typing. Its size is 4000, or max for longer values, so long patterns are not truncated.",
    "Entity string properties that map to NOT NULL columns are initialized to string.Empty to avoid nullable warnings. Dapper overwrites them with the column values when it reads a row.",
    "The [Table] and [Key] data annotations are kept on the entities as documentation, with the {{schema}} placeholder. The EF-specific [PrimaryKey] attribute and the Microsoft.EntityFrameworkCore using were removed, because no EF package is referenced. Dapper maps columns to properties by name."
  ]
}
```