FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    // The source query runs CONCAT of SQL Server, which reads NULL as an empty string.
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                Label = c.Name + " (" + (c.Notes ?? "") + ")"
            });
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    // The grouped subquery has no row for a product without matching lines, so Descriptions is null there,
    // as STRING_AGG gives it; string.Join without the grouping would give an empty string.
    public static IQueryable FindProductLineDescriptions(DbContext ctx) =>
        ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 20)
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                Descriptions = ctx.Set<ShopOrderLine>()
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 2)
                    .GroupBy(ol => ol.ProductId)
                    .Select(g => string.Join("; ", g.OrderBy(ol => ol.LineNumber).Select(ol => ol.Description)))
                    .FirstOrDefault()
            });
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    // EF Core gives 0 for a sum over no values, SUM of the source query gives NULL.
    public static IQueryable FindParentSumByName(DbContext ctx) =>
        ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(d => d.ParentDepartmentId != null) == 0
                    ? null
                    : (long?)g.Sum(d => d.ParentDepartmentId)
            });
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    // The source query runs CONCAT of SQL Server, which reads NULL as an empty string.
    public static IQueryable FindCustomersByLabel(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Where(c => EF.Functions.Like(c.Name + " " + (c.Notes ?? ""), "%e%"))
            .Select(c => new
            {
                c.CustomerId,
                c.Name
            });
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    // STRING_AGG of the source query skips NULL notes and gives NULL for a group that has no other;
    // string.Join would keep them as empty strings and give an empty string for such a group.
    public static IQueryable FindAllocationNotes(DbContext ctx) =>
        ctx.Set<ShopOrderLineAllocation>()
            .GroupBy(a => new { a.CompanyId, a.OrderId, a.LineNumber })
            .Select(g => new
            {
                g.Key.CompanyId,
                g.Key.OrderId,
                g.Key.LineNumber,
                Notes = g.Count(a => a.Notes != null) == 0
                    ? null
                    : string.Join("; ", g.Where(a => a.Notes != null).OrderBy(a => a.AllocationId).Select(a => a.Notes))
            });
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    // SUM of the source query is NULL for a product without links, which excludes the product;
    // EF Core gives 0 for that sum, so the existence of a link is tested separately.
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx) =>
        ctx.Set<ShopProduct>()
            .Where(p => ctx.Set<ShopProductLink>().Any(l => l.FromProductId == p.ProductId)
                && p.ProductId >= ctx.Set<ShopProductLink>()
                    .Where(l => l.FromProductId == p.ProductId)
                    .Sum(l => l.LinkId))
            .Select(p => new
            {
                p.ProductId
            });
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    // The source query runs CONCAT of SQL Server, which reads NULL as an empty string and is never NULL itself:
    // a customer without notes is shown as "Name ()", and the fallback to Name is never reached.
    public static IQueryable FindDisplayNames(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                DisplayName = (c.Name + " (" + (c.Notes ?? "") + ")") ?? c.Name
            });
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK / Claude Code): environment details (working directory, platform, shell, OS version, date) and general instructions on tools and time estimates. Ignored, except that the model name in this report comes from it.",
    "Account context attached to the message by Claude Code: the e-mail address of the user. Ignored and not repeated here."
  ],
  "assumptions": [
    "Hibernate renders JPQL concat(...) on SQL Server as the native CONCAT function, which reads NULL as an empty string. A customer without Notes therefore gets 'Name ()' in FindCustomerLabels and FindDisplayNames (the coalesce never falls back to Name), and FindCustomersByLabel searches 'Name ' for that customer. This is from memory of the dialect and was not checked against its source; if concat were rendered with the + operator, these three queries would differ for rows with NULL Notes.",
    "listagg is rendered as STRING_AGG, which skips NULL values and gives NULL when nothing remains, while EF Core translates string.Join to COALESCE(STRING_AGG(...), ''). FindAllocationNotes therefore filters NULL Notes and returns null for a group without any, and FindProductLineDescriptions groups its subquery so that a product without matching lines gets null.",
    "EF Core translates Sum to COALESCE(SUM(...), 0), while SUM in the source gives NULL over no values. FindParentSumByName therefore returns null for a group without parent ids, and FindProductsAtOrAboveLinkSum requires at least one link.",
    "ParentSum is of type long?, because Hibernate returns the sum over an Integer attribute as Long.",
    "FindProductLineDescriptions orders by LineNumber alone, as the source does. The order of lines from different orders that share a LineNumber is undefined in both versions.",
    "The @IdClass classes OrderLineId and OrderLineAllocationId are replaced by [PrimaryKey], because EF Core needs no id class.",
    "Column lengths, varchar(32) and decimal(18,4) are taken from the DDL, because the Java mapping does not state them. DatabaseGeneratedOption.None is set on the single-column keys without @GeneratedValue, because EF Core would otherwise assume an identity column.",
    "ParentDepartmentId is read-only in Hibernate (insertable and updatable are false). In EF Core it is the foreign key property of parent and stays writable; no query depends on this.",
    "The table ShopOrders has no entity in the input, so none was added.",
    "Each query method keeps the name of its query. Its class carries the suffix Query, because C# does not allow a member to have the name of its enclosing type.",
    "The translation was neither compiled nor run."
  ]
}
```