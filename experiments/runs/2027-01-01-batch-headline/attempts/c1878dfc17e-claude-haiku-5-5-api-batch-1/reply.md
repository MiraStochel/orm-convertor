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
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT [ol].[ProductId] AS [ProductId],
                   COUNT(DISTINCT [ol].[OrderId]) AS [Orders]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            GROUP BY [ol].[ProductId]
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
    "The query class is named FindResultQuery because a C# member cannot have the same name as its enclosing type; the public static method is named FindResult as the query requires.",
    "FindResult has no filter: the EF query groups all rows of ShopOrderLines, so the SQL reads the whole table with GROUP BY ProductId.",
    "The EF expression g.Select(x => x.OrderId).Distinct().Count() is translated to COUNT(DISTINCT OrderId), which is how EF Core translates it.",
    "The rows are returned as dynamic rows (Dapper DapperRow) with the columns ProductId and Orders in that order; Query<dynamic> followed by ToList gives List<dynamic>.",
    "The SQL has no parameters, so no anonymous parameter object is passed to Dapper.",
    "The table name is written as [{{schema}}].[ShopOrderLines] with bracket quoting; the placeholder is replaced by the real schema before compilation.",
    "All entity classes are in one file, Shop.cs, in the file-scoped namespace Shop, with [Table(..., Schema = \"{{schema}}\")] kept on every class.",
    "The EF-only [PrimaryKey] attributes are dropped because Dapper does not use them and they belong to Entity Framework Core; the composite keys are therefore not marked in the entity classes.",
    "The [Key] attributes from System.ComponentModel.DataAnnotations are kept on the single-column keys; they are ignored by Dapper.",
    "Non-nullable reference-type string properties are initialised with null! to avoid nullable-reference warnings; the mapped values and column types are unchanged.",
    "The entity classes are not used by FindResult, which returns dynamic rows; they are translated because every input file must be translated.",
    "No transaction, timeout setting or type handler is added, in line with the caller's environment."
  ]
}
```