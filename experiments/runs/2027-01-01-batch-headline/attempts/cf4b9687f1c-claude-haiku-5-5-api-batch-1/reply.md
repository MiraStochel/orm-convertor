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

[NotMapped]
public class FindResultRow
{
    public int ProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        // Walk lengths 1 to 11 (the anchor plus the ten recursions allowed by MAXRECURSION 10).
        IQueryable<int> reached = links
            .Where(l => l.FromProductId == 1)
            .Select(l => l.ToProductId);

        IQueryable<int> frontier = reached;

        for (int depth = 2; depth <= 11; depth++)
        {
            IQueryable<int> previous = frontier;
            frontier = links
                .Where(l => previous.Contains(l.FromProductId))
                .Select(l => l.ToProductId);

            // Product 1 is only reported by the anchor (a direct link from 1 to 1), as in the source CTE.
            reached = reached.Union(frontier.Where(p => p != 1));
        }

        return reached.Select(p => new FindResultRow { ProductId = p });
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult.sql is not sent through EF Core as raw SQL: SqlQueryRaw and FromSqlRaw wrap the statement in a derived table, which cannot contain a WITH clause or an OPTION clause. The query is therefore written in LINQ, and no SqlQuery file is needed.",
    "The recursive CTE is replaced by eleven unrolled levels of link expansion (walk lengths 1 to 11, the anchor plus MAXRECURSION 10 recursions). Its result is combined with Union, which gives DISTINCT. Product 1 is kept only from the first level, so a direct link from 1 to 1 still yields 1, and walks that return to 1 add nothing, as the CTE's path check does.",
    "Equivalence of rows holds when the CTE does not exceed its recursion limit. If a simple path of twelve or more links leaves product 1, the SQL Server source fails with error 530 and the translation returns rows instead of failing. This difference is not reproduced.",
    "Each FindResult row is a class, FindResultRow, with a single ProductId property. It is marked NotMapped so that it is not registered as an entity type.",
    "The table of ShopProductLink is ShopProductLinks, as the SQL says. Its columns are LinkId, FromProductId and ToProductId, the same names as the properties. The table names of the other entities are not given in the input, so I assumed the plural of the class name: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts and ShopDepartments.",
    "Column names equal property names, and the column nullability follows the declared types: non-nullable reference types are NOT NULL, and the nullable ones are NULL. The Required attribute states the same for the non-nullable strings.",
    "Composite keys are declared with the PrimaryKey attribute in the order of the input properties: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Single keys use the Key attribute.",
    "Decimal columns carry the TypeName decimal(18, 2). The input gives no precision, and this choice only avoids EF Core's default-precision warning. It does not affect the rows read by the FindResult query.",
    "The non-nullable string properties are initialised with null! so that the nullable build gives no warnings. Property names and types are unchanged.",
    "The input has no Dapper query methods in C#, only entity classes, so the query file is the translation of the SQL file alone.",
    "The entity file uses its own using directives, including using System for DateTime, because the CSharpEntity role names no implicit usings."
  ]
}
```