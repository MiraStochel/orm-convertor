FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string Sku { get; set; }

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }

}
```

FILE: FindMostExpensiveLinePerProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(
            """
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
            """).ToList();
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System;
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
        return connection.Query<ShopProduct>(
            """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[ProductName] LIKE @pattern
            """, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface with account context (the user's e-mail address) - ignored, not used in the translation and not repeated here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name) - ignored except for the model name reported above."
  ],
  "assumptions": [
    "Entity classes: kept exactly as the program generated them. Dapper has no mapping metadata, so table name, schema, primary keys and nullability of the source model are not recorded on the classes; table and schema appear only in the SQL texts as [{{schema}}].[Table], and columns map to properties by identical names.",
    "FindMostExpensiveLinePerProduct (written new; the program generated no artifact): the method returns List<ShopOrderLine> although the source member is declared void, because the task states that both queries return rows of the entity class. The SQL reproduces the shape EF Core generates for GroupBy(...).Select(g => g.OrderBy...First()): the grouped ProductId values left-joined to the ROW_NUMBER() OVER(PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId, OrderId) <= 1 row, so that the server plans it the same way as the source query.",
    "FindMostExpensiveLinePerProduct: the input does not hold what the query needs to be deterministic - the ordering UnitPrice DESC, CompanyId, OrderId is not total. Two lines of the same order (same CompanyId and OrderId, different LineNumber) with the same ProductId and the same UnitPrice tie, and neither the source nor the server defines which of them First() returns. I deliberately added no further tiebreaker (e.g. LineNumber) and kept the ordering of the source unchanged, assuming that the same SQL shape over the same data makes the same choice; in such a tie the returned row can still differ from the source's.",
    "FindProductsMatching (corrected): the program's method took 'pattern' and left the guard and the pattern computation to the caller. The task requires the parameter 'text', so the method now takes 'text', returns an empty list without running the query when text is null, white space or shorter than 3 characters (length checked before trimming, as in the source), and computes pattern = \"%\" + text.Trim() + \"%\" itself. With that it returns the same rows as the source: EF.Functions.Like without an escape character translates to a plain LIKE with no ESCAPE clause, and both EF Core and Dapper send the string as an nvarchar parameter against the NVARCHAR column. Wildcard characters inside text (%, _, [) act as wildcards in both.",
    "FindProductsMatching: SELECT * was replaced with the explicit column list and the table name was bracketed as in the DDL; this does not change the rows.",
    "Neither source query has an ORDER BY over its result, so the order of the returned rows is undefined in the source and in the translation; I assume the comparison does not depend on row order.",
    "The program's extra file 'SqlQuery.sql | SqlQuery' was dropped: the task allows only the roles CSharpEntity and CSharpQuery and nothing else, and the SQL text is contained in the query file.",
    "The query files keep explicit using directives for System, System.Collections.Generic and System.Linq beside the implicit usings of the caller; this duplicates them harmlessly, as the program's compiled output already did.",
    "The entity classes keep non-nullable string properties without initializers as in the input; under nullable reference types this yields warnings (CS8618), not errors, as the program's output already compiled.",
    "Nothing was compiled or run for this answer; no tool, web search or outside source was used."
  ]
}
```