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
    public string Name { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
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
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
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
    public string ProductName { get; set; }

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; }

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
    public string Name { get; set; }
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    // Level 1 holds the targets of the links leaving product 1 (a self-link 1 -> 1 yields 1).
    // Every later level follows links into products other than 1, so product 1 is never re-entered.
    // Eleven levels cover every walk the recursive CTE can produce without its MAXRECURSION 10 error.
    public static IQueryable FindResult(DbContext ctx)
    {
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        IQueryable<int> frontier = links
            .Where(l => l.FromProductId == 1)
            .Select(l => l.ToProductId);

        IQueryable<int> reached = frontier;

        for (int level = 2; level <= 11; level++)
        {
            IQueryable<int> previous = frontier;
            frontier = links
                .Where(l => l.ToProductId != 1 && previous.Contains(l.FromProductId))
                .Select(l => l.ToProductId);
            reached = reached.Union(frontier);
        }

        return reached.Distinct().Select(productId => new { ProductId = productId });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The recursive CTE in FindResult.sql cannot be run through FromSqlRaw or SqlQueryRaw: EF Core wraps the SQL text in a derived table, and SQL Server rejects WITH and OPTION inside one. So FindResult is written in LINQ and the SQL file gets no SqlQuery translation.",
    "The recursion is unrolled to 11 levels. This matches the source whenever the source succeeds. The source fails with error 530 when a cycle-free path is longer than 11 links, and the translation returns rows in that case instead.",
    "The source's cycle check only blocks re-entering a product. The translation reproduces this by excluding product 1 from every level after the first, and it keeps a self-link 1 -> 1 as a result row, as the anchor of the source does.",
    "The result is a non-generic IQueryable of an anonymous type with member ProductId. The method is named FindResult, so the class around it is named FindResultQuery, because a member cannot share its enclosing class's name.",
    "Every table is mapped with [Table(..., Schema = \"{{schema}}\")]. No navigation properties or foreign-key relationships are modelled, since the queries do not need them.",
    "ShopCustomers.CustomerId is an identity key. The single-column primary keys of ShopProducts, ShopDepartments and ShopProductLinks are not identity columns, so they are marked DatabaseGenerated None. Composite keys use the class-level [PrimaryKey] attribute in the column order of the DDL.",
    "Column types are set explicitly with TypeName where the default mapping would differ: datetime2(3), decimal(18,4) and varchar(32). Length limits come from [MaxLength] and required-ness from [Required] on the non-null NVARCHAR columns.",
    "The nullable-reference warnings of the input (CS8618 on non-nullable string properties without initializers) are left unchanged, since the input declares them that way and they are warnings, not errors.",
    "Input file FindResult.sql is translated into the CSharpQuery file FindResult.cs, and no SqlQuery file is produced because no SQL is sent through EF Core."
  ]
}
```