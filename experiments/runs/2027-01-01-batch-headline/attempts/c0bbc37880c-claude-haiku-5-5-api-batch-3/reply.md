FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT g.[Lines] AS [Lines],
                   COUNT(*) AS [Orders]
            FROM (
                SELECT ol.[CompanyId], ol.[OrderId], COUNT(*) AS [Lines]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.[CompanyId], ol.[OrderId]
            ) AS g
            WHERE g.[CompanyId] > 1
            GROUP BY g.[Lines];
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query is translated as a static method FindResult(IDbConnection connection) with no parameters, because the source takes no arguments and the call convention gives only the connection.",
    "The query class is named FindResultQuery, because a member cannot carry the same name as its enclosing class and the method is named FindResult.",
    "The outer Where(lc => lc.CompanyId > 1) filters on a grouping key, so it is placed in the WHERE of the outer query over the derived table; this is equivalent to filtering before grouping.",
    "Lines is COUNT(*) per (CompanyId, OrderId) and Orders is COUNT(*) per distinct Lines value, matching the two GroupBy steps of the source; COUNT yields int, so the dynamic columns are int.",
    "No ORDER BY is added, since the order of rows is not compared.",
    "No parameters are passed to Dapper, since the query has none; the SQL is a constant raw string literal with the {{schema}} placeholder on the ShopOrderLines table.",
    "The entity classes in Shop.cs are plain classes without EF attributes, with names and types taken from the table columns; the non-nullable reference properties are initialised to string.Empty to avoid nullable warnings.",
    "The entity classes are kept in one file, Shop.cs, mirroring the input file; they are not used by FindResult, which returns dynamic rows.",
    "System is not repeated in Shop.cs because the caller supplies the implicit using System.",
    "Dapper's default column-to-property mapping is used; the column names of the tables match the property names exactly, so no aliases or type handlers are needed for the entities."
  ]
}
```