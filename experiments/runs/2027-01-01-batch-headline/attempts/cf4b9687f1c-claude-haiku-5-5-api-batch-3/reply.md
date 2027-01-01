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
    public int CustomerId { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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

    [Required]
    public string ProductName { get; set; } = null!;

    [Required]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
    }

    public static IQueryable<Row> FindResult(DbContext ctx)
    {
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        // Walks of exactly one link from product 1 (the anchor member of the recursive CTE).
        IQueryable<int> level = links
            .Where(l => l.FromProductId == 1)
            .Select(l => l.ToProductId);

        IQueryable<int> reached = level;

        // The recursive member never extends a walk into product 1, because product 1 is always
        // in the path of the source query. Levels 2 to 11 correspond to the recursion levels
        // allowed by OPTION (MAXRECURSION 10) in the source.
        for (int depth = 2; depth <= 11; depth++)
        {
            IQueryable<int> previous = level;

            level = links
                .Where(l => l.ToProductId != 1 && previous.Contains(l.FromProductId))
                .Select(l => l.ToProductId);

            reached = reached.Union(level);
        }

        return reached
            .Distinct()
            .Select(p => new Row { ProductId = p });
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the table ShopProductLinks is named in the input (by the SQL text). The other table names are assumed to be the plural of the class names: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments.",
    "Column names equal the property names, and the entity classes map to their tables with no other changes.",
    "Composite keys are assumed from the identifying columns: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Single keys are marked with [Key]. EF Core's convention for a single integer key (identity) is left as it is; it does not affect reads.",
    "Non-nullable string properties are marked [Required] and initialised with null! so that the nullable analysis reports no warnings. Nullable CLR types map to nullable columns.",
    "The decimal columns are assumed to be decimal(18, 2) and are declared with that TypeName. Reads do not depend on this.",
    "FindResult.sql is not translated into a raw SQL query. EF Core wraps FromSql and SqlQuery text in a subquery, and a recursive WITH clause and an OPTION clause are not allowed inside a subquery in SQL Server. The recursion is therefore written in LINQ as a bounded unrolling of 11 levels (the anchor plus 10 recursion levels, matching MAXRECURSION 10). No SqlQuery file is supplied.",
    "The LINQ translation reproduces the path rules of the source: product 1 is never re-entered by the recursive member, and a self-link on product 1 still yields ProductId 1. Its result set equals the source's distinct set whenever the source does not fail.",
    "Deviation: when the source would exceed MAXRECURSION 10 (a simple path of 12 or more links from product 1, or a longer simple path through cycles), the source raises an error and the translation returns rows. The translation does not reproduce this error.",
    "The projection class Row is nested inside the static class FindResultQuery so that it is not a top-level public class of a query file. Nested names avoid a clash with the method name FindResult.",
    "The query file has no using directives beyond Microsoft.EntityFrameworkCore, because the implicit usings cover System, System.Collections.Generic and System.Linq."
  ]
}
```