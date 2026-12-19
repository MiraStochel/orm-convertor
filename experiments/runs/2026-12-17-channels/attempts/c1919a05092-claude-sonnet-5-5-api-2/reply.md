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

    [Column("Name")]
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    [MaxLength(400)]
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

    [Column("Description")]
    [Required]
    [MaxLength(200)]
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

    [Column("Notes")]
    [MaxLength(400)]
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

    [Column("ProductName")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Column("Sku", TypeName = "varchar(32)")]
    [Required]
    [MaxLength(32)]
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

    [Column("Name")]
    [Required]
    [MaxLength(100)]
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

public static class FindCustomerLabelsQueries
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + (c.Notes ?? "") + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class ProductLineDescriptionRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string? Descriptions { get; set; }
}

public static class FindProductLineDescriptionsQueries
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<ProductLineDescriptionRow>(
            @"select p.ProductId as ProductId, p.ProductName as ProductName,
       (select string_agg(ol.Description, '; ') within group (order by ol.LineNumber asc)
        from [{{schema}}].[ShopOrderLines] ol
        where ol.ProductId = p.ProductId and ol.Quantity > 2) as Descriptions
from [{{schema}}].[ShopProducts] p
where p.UnitPrice > 20");
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
select p.ProductId as ProductId, p.ProductName as ProductName,
       (select string_agg(ol.Description, '; ') within group (order by ol.LineNumber asc)
        from [{{schema}}].[ShopOrderLines] ol
        where ol.ProductId = p.ProductId and ol.Quantity > 2) as Descriptions
from [{{schema}}].[ShopProducts] p
where p.UnitPrice > 20
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQueries
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(x => (long?)x.ParentDepartmentId)
            });
    }
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQueries
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => EF.Functions.Like(c.Name + " " + (c.Notes ?? ""), "%e%"))
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Name = c.Name
            });
    }
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class AllocationNotesRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public string? Notes { get; set; }
}

public static class FindAllocationNotesQueries
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<AllocationNotesRow>(
            @"select a.CompanyId as CompanyId, a.OrderId as OrderId, a.LineNumber as LineNumber,
       string_agg(a.Notes, '; ') within group (order by a.AllocationId asc) as Notes
from [{{schema}}].[ShopOrderLineAllocations] a
group by a.CompanyId, a.OrderId, a.LineNumber");
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
select a.CompanyId as CompanyId, a.OrderId as OrderId, a.LineNumber as LineNumber,
       string_agg(a.Notes, '; ') within group (order by a.AllocationId asc) as Notes
from [{{schema}}].[ShopOrderLineAllocations] a
group by a.CompanyId, a.OrderId, a.LineNumber
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQueries
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        var links = ctx.Set<ShopProductLink>();
        return ctx.Set<ShopProduct>()
            .Where(p => (long?)p.ProductId >=
                links.Where(l => l.FromProductId == p.ProductId).Sum(l => (long?)l.LinkId))
            .Select(p => new { ProductId = p.ProductId });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQueries
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = (c.Name + " (" + (c.Notes ?? "") + ")") ?? c.Name
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), Claude Opus 4.x family",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "HQL concat() on SQL Server renders as CONCAT(), which treats NULL as an empty string. In LINQ I therefore wrote (Notes ?? \"\") inside every concatenation, since the + operator would give NULL. In FindDisplayNames the coalesce can never fall back to Name, because the concat is never null. I kept it for fidelity.",
    "HQL like on the concat result is translated with EF.Functions.Like(..., \"%e%\"), which keeps the database collation behaviour.",
    "Hibernate's sum() over an Integer returns Long, so the sums are cast to long? in LINQ. An empty or all-null group gives NULL, as in Hibernate. In FindProductsAtOrAboveLinkSum a product with no links has a NULL sum, so the comparison is false and the row is excluded, as in the source.",
    "listagg ... within group is rendered by Hibernate on SQL Server as STRING_AGG ... WITHIN GROUP, which skips NULL values. I could not rely on EF Core 10 translating an ordered string aggregate, in a correlated subquery or in a group, so both listagg queries use SqlQueryRaw with the SQL repeated in a .sql file. Each has a small public DTO class in its query file; these are not entity types and are not in the entity files.",
    "The SQL texts have no trailing semicolon and no top-level ORDER BY. The ORDER BY inside WITHIN GROUP is part of the aggregate.",
    "Multi-column queries return anonymous types or DTOs whose member names are the select aliases. FindProductsAtOrAboveLinkSum returns an anonymous type with ProductId.",
    "ShopDepartment keeps the lowercase navigation property 'parent' from the source, linked to the scalar ParentDepartmentId through [ForeignKey]. The Java mapping has insertable=false and updatable=false, which does not matter because nothing is written.",
    "No entities were written for ShopOrders or ShopProductLinks navigations, because the Java input has no ShopOrder class and no relationships beyond ShopDepartment.parent.",
    "Java Integer ids are mapped to int. Nullable Java columns (Notes, ParentDepartmentId) are mapped to nullable C# types. Product keys and department keys use DatabaseGeneratedOption.None because the tables have no identity on them.",
    "Column types are set explicitly where it matters: decimal(18,4) for prices and varchar(32) for Sku.",
    "No tool, source or extra context was used by me or by my interface."
  ]
}
```