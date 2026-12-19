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

FILE: FindGroupingOverAGroupedResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindGroupingOverAGroupedResultQuery
{
    public static List<dynamic> FindGroupingOverAGroupedResult(IDbConnection connection)
    {
        const string sql = """
            SELECT g.Lines AS Lines, COUNT(*) AS Orders
            FROM (
                SELECT ol.CompanyId, ol.OrderId, COUNT(*) AS Lines
                FROM {{schema}}.ShopOrderLines AS ol
                GROUP BY ol.CompanyId, ol.OrderId
            ) AS g
            WHERE g.CompanyId > 1
            GROUP BY g.Lines
            """;

        return connection.Query(sql).ToList();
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
    "The entity classes are plain classes without EF Core or DataAnnotations attributes, because Dapper maps by column name and the SQL text is written by hand. The [Table], [Key] and [PrimaryKey] annotations are therefore not carried over.",
    "Non-nullable string properties are initialised to string.Empty so that the build produces no nullable-reference warnings. Nullable columns (Notes, ParentDepartmentId) keep their nullable types.",
    "All entity classes are in one file, Shop.cs, in the namespace Shop.",
    "The EF query groups ShopOrderLines by (CompanyId, OrderId), counts the lines per order, keeps orders with CompanyId > 1, groups those by line count and counts the orders in each group. The SQL reproduces this with a derived table and an outer GROUP BY; the filter on CompanyId is applied in the outer WHERE, which is equivalent because CompanyId is a grouping key.",
    "COUNT(*) yields int in SQL Server, which Dapper returns as int in the dynamic row, matching the int results of EF Count().",
    "The schema placeholder {{schema}} is written as the schema qualifier of ShopOrderLines in the SQL text, and it is left as is for the caller's replacement.",
    "The query has no parameters, so the method takes only the IDbConnection and calls Query without an anonymous parameter object.",
    "Dapper's dynamic query is buffered and materialised into a List<dynamic> through ToList(), so the method returns the full result set as the source ToList() does.",
    "The query class is named FindGroupingOverAGroupedResultQuery and the file is named FindGroupingOverAGroupedResult.cs, so that the file name ends in .cs as the role requires.",
    "The method uses a C# 11 raw string literal for the SQL, which is valid for C# 14."
  ]
}
```