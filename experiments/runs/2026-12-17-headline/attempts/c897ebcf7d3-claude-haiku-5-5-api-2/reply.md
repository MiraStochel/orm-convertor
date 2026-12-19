FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRecursiveWalkOfACyclicGraphQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
    }

    public static IQueryable<Row> FindRecursiveWalkOfACyclicGraph(DbContext ctx)
    {
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        // Products reached by walks of exactly one link from product 1.
        IQueryable<int> level = links
            .Where(l => l.FromProductId == 1)
            .Select(l => l.ToProductId);

        IQueryable<int> result = level.Distinct();

        // Products reached by walks of exactly 2..10 links; product 1 is excluded
        // from these levels because the recursive member of the source never adds it.
        for (int depth = 2; depth <= 10; depth++)
        {
            IQueryable<int> previous = level;
            level = links
                .Where(l => previous.Contains(l.FromProductId))
                .Select(l => l.ToProductId);
            result = result.Union(level.Where(p => p != 1));
        }

        return result.Select(p => new Row { ProductId = p });
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity files: all seven tables are mapped in one file, Shop.cs, with [Table(..., Schema = \"{{schema}}\")] on each class. No navigation properties and no foreign-key configuration are added; the caller registers the entity classes only.",
    "Keys: ShopCustomer uses [Key] with an identity column. Composite keys use [PrimaryKey] on the class. Every non-identity key column is marked DatabaseGenerated None.",
    "Types: VARCHAR(32) maps to varchar(32) via TypeName, DECIMAL(18,4) to decimal(18,4), DATETIME2(3) to datetime2(3). NVARCHAR lengths map to MaxLength. Nullable SQL columns map to nullable C# types.",
    "The source SQL is not executed through EF Core. A CTE with OPTION (MAXRECURSION 10) cannot be placed inside the subquery that EF Core wraps around FromSqlRaw/SqlQueryRaw SQL (from my knowledge of EF Core, not tested here). The query is therefore written in LINQ, so no SqlQuery file is produced.",
    "The LINQ form unrolls the recursion into ten levels. Level 1 holds the links from product 1; each later level holds the targets of links whose source is in the previous level. The result is the union of the levels, with product 1 removed from levels 2 to 10. This gives the same product set as the source CTE whenever the source does not raise error 530 (recursion limit exceeded).",
    "Error 530 is not reproduced. The source raises an error when a simple path of eleven links starts at product 1; the translation returns rows in that case instead.",
    "Product 1 appears in the result only through a direct self-link (FromProductId = 1 and ToProductId = 1), as in the source anchor member.",
    "The result type is a nested public class Row (ProductId) inside the static query class, so the caller does not register it as an entity. The static class is named FindRecursiveWalkOfACyclicGraphQuery because a member cannot share the name of its enclosing type.",
    "The source .sql file is translated to the query file FindRecursiveWalkOfACyclicGraph.cs; no .sql file is produced because the query is not written as SQL through EF Core.",
    "The row order is not compared, so the query has no ordering. Duplicate ProductId values are removed by Distinct and by Union, as the source's SELECT DISTINCT does.",
    "Schema: every table name carries the placeholder {{schema}} in the Table attribute, as required."
  ]
}
```