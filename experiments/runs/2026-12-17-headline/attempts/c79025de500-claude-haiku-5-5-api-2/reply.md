FILE: Shop.cs | CSharpEntity
```csharp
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

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindCaseOverExistsInAProjection.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCaseOverExistsInAProjectionQuery
{
    private const string Sql = """
        SELECT ol.[LineNumber] AS [LineNumber],
               CASE WHEN EXISTS (
                   SELECT 1
                   FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                   WHERE a.[CompanyId] = ol.[CompanyId]
                     AND a.[OrderId] = ol.[OrderId]
                     AND a.[LineNumber] = ol.[LineNumber])
               THEN 1 ELSE 0 END AS [IsAllocated]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[Quantity] > 1;
        """;

    public static List<dynamic> FindCaseOverExistsInAProjection(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes from Shop.cs are translated into one entity file named Shop.cs in namespace Shop, with the [Table] attributes kept and {{schema}} written as the schema.",
    "The EF Core [PrimaryKey] attribute is dropped because it belongs to Microsoft.EntityFrameworkCore, which is not available; Dapper does not need key metadata. [Key] attributes from System.ComponentModel.DataAnnotations are kept on the single-column keys.",
    "Non-nullable string properties receive = string.Empty to avoid nullable warnings; their types are otherwise unchanged.",
    "The using System; directive is omitted because System is an implicit using supplied by the caller.",
    "The query has no parameters, so the method takes only IDbConnection connection and calls connection.Query(sql) without a parameter object.",
    "The source's Any(...) inside the projection is translated to a correlated EXISTS inside a CASE expression that yields int 1 or 0, matching the source's int-typed IsAllocated; LineNumber is aliased to match the source's field name.",
    "The query file is named FindCaseOverExistsInAProjection.query.cs, keeping the source file name, and its class is FindCaseOverExistsInAProjectionQuery; the method keeps the source name FindCaseOverExistsInAProjection and returns List<dynamic>.",
    "The SQL is T-SQL with the table references written as [{{schema}}].[TableName]; no ORDER BY is added because the row order is not compared.",
    "The Dapper dynamic rows expose the column names LineNumber and IsAllocated as the caller expects.",
    "The source's ctx-based LINQ is assumed to be a plain query over the tables named by the entity classes, with no global filters or other mapping configuration."
  ]
}
```