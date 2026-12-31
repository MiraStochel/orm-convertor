FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

// Table: {{schema}}.ShopCustomers
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

// Table: {{schema}}.ShopOrders  (primary key: CompanyId, OrderId)
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Table: {{schema}}.ShopOrderLines  (primary key: CompanyId, OrderId, LineNumber)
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

// Table: {{schema}}.ShopOrderLineAllocations  (primary key: CompanyId, OrderId, LineNumber, AllocationId)
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

// Table: {{schema}}.ShopProducts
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
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProduct
{
    private const string Sql = """
        SELECT [t].[CompanyId],
               [t].[OrderId],
               [t].[LineNumber],
               [t].[ProductId],
               [t].[Description],
               [t].[Quantity],
               [t].[UnitPrice]
        FROM (
            SELECT [ol].[CompanyId],
                   [ol].[OrderId],
                   [ol].[LineNumber],
                   [ol].[ProductId],
                   [ol].[Description],
                   [ol].[Quantity],
                   [ol].[UnitPrice],
                   ROW_NUMBER() OVER (
                       PARTITION BY [ol].[ProductId]
                       ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId] ASC, [ol].[OrderId] ASC
                   ) AS [__row_number]
            FROM {{schema}}.[ShopOrderLines] AS [ol]
        ) AS [t]
        WHERE [t].[__row_number] = 1
        """;

    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsMatching
{
    private const string Sql = """
        SELECT [p].[ProductId],
               [p].[ProductName],
               [p].[Sku],
               [p].[UnitPrice],
               [p].[IsDiscontinued]
        FROM {{schema}}.[ShopProducts] AS [p]
        WHERE [p].[ProductName] LIKE @pattern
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
  "model": "Qwen3.8-Max",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column names equal the entity property names, since the input uses EF conventions with no HasColumnName / Column attributes; Dapper maps the selected columns to the properties by name (MatchNamesWithUnderscores stays false).",
    "The EF attributes ([Table], [Key], [PrimaryKey]) carry no meaning for Dapper, so they were dropped; the schema {{schema}} is written in the SQL text of every query instead, and is also noted in comments in the entity file.",
    "GroupBy(ProductId) + OrderByDescending(UnitPrice).ThenBy(CompanyId).ThenBy(OrderId).First() was translated as ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId ASC, OrderId ASC) = 1, which is the shape EF Core generates for SQL Server; ties beyond those three keys stay non-deterministic in both versions.",
    "No ORDER BY was added to either query: the source queries specify none, so the row order is not part of the contract; the comparison is assumed to be by row content, not by order.",
    "EF.Functions.Like(p.ProductName, pattern) was translated to a plain parameterised T-SQL LIKE with no ESCAPE clause (the input supplies none) and no explicit collation: case-insensitivity comes from the database collation SQL_Latin1_General_CP1_CI_AS, as it does for EF.",
    "The guard (IsNullOrWhiteSpace or Length < 3 -> empty list) and the pattern construction '%' + text.Trim() + '%' were kept verbatim, so the method parameter stays named 'text'; the SQL parameter is named 'pattern' (Dapper's anonymous object).",
    "Non-nullable reference-typed properties are initialised with '= null!;' so the file compiles without nullable warnings under nullable reference types; their declared types are unchanged from the input.",
    "FindMostExpensiveLinePerProduct takes only the connection, because its source query has no parameters; connection.Query<T>(sql) is called without a parameter object.",
    "Dapper reads/writes int<->int, decimal<->decimal, DateTime<->datetime/datetime2, bool<->bit and string<->nvarchar with its default mappings; no type handlers, type maps or SqlMapper.Settings changes are made, and no driver-specific types are referenced (only System.Data.IDbConnection)."
  ]
}
```