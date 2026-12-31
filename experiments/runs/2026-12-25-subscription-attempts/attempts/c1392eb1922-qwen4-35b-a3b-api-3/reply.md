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
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId))]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Column("PlacedAt")]
    public virtual DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public virtual bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public virtual string Description { get; set; } = null!;

    [Column("Quantity")]
    public virtual int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Column("AllocationId")]
    public virtual int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public virtual int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku", TypeName = "varchar(32)")]
    public virtual string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public virtual ShopDepartment? Parent { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LinkId { get; set; }

    [Column("FromProductId")]
    public virtual int FromProductId { get; set; }

    [Column("ToProductId")]
    public virtual int ToProductId { get; set; }
}
```

FILE: FindDepartmentParents.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParents
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        // HQL "d.Parent.Name" is an implicit inner join: rows without a parent are not returned.
        return ctx.Set<ShopDepartment>()
            .Where(d => d.Parent != null)
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                ParentName = d.Parent!.Name
            });
    }
}
```

FILE: FindAverageByProduct.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProduct
{
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = g.Average(ol => ol.Quantity)
            });
    }
}
```

FILE: FindBulkQuantities.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantities
{
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        // The HQL scalar sub-select yields NULL when a product has no bulk line,
        // so the projected values are made nullable before summing.
        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = ctx.Set<ShopOrderLine>()
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    .Select(ol => (int?)ol.Quantity)
                    .Sum()
            });
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProducts
{
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        // "having avg(ol.Quantity) > 5" is expressed as a filter over the grouped
        // projection, which the provider turns into the same grouped SQL.
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = g.Average(ol => ol.Quantity)
            })
            .Where(x => x.AverageQuantity > 5)
            .Select(x => new
            {
                ProductId = x.ProductId
            });
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabels
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        // SQL Server CONCAT treats a NULL argument as the empty string; with
        // CONCAT_NULL_YIELDS_NULL on the plain + operator would not, so the
        // nullable Notes value is coalesced explicitly.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + (c.Notes ?? "") + ")"
            });
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderTools
{
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        // A department without a parent makes the <> comparison unknown and is
        // dropped, exactly as the HQL implicit inner join drops it.
        return ctx.Set<ShopDepartment>()
            .Where(d => d.Parent!.Name != "Tools")
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name
            });
    }
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverage
{
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= ctx.Set<ShopOrderLine>()
                .Select(x => x.Quantity)
                .Average())
            .Select(ol => new
            {
                LineNumber = ol.LineNumber,
                Quantity = ol.Quantity
            });
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByName
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        // sum over a nullable column stays nullable: a group whose parents are
        // all NULL sums to NULL, as SQL SUM does.
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(d => d.ParentDepartmentId)
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model, as surfaced by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query file/class and method names are the base names of the .hql files (FindDepartmentParents, FindAverageByProduct, ...); each is a public static class in namespace Shop with one public static method taking only DbContext ctx, as the answer form requires.",
    "Projections are anonymous types returned as non-generic IQueryable, since the caller compares rows member-by-member against the HQL aliases.",
    "HQL path expressions (d.Parent.Name, d.Parent.Name <> 'Tools') are implicit inner joins. FindDepartmentParents therefore adds Where(d => d.Parent != null) so childless departments are excluded; FindDepartmentsNotUnderTools needs no extra filter because the <> comparison is unknown for a NULL parent and drops those rows either way.",
    "HQL concat() is treated as SQL Server CONCAT (NULL argument becomes the empty string). EF Core has no CONCAT translation, so FindCustomerLabels uses c.Name + \" (\" + (c.Notes ?? \"\") + \")\", which yields the same strings under CONCAT_NULL_YIELDS_NULL.",
    "avg/sum are translated with LINQ Average/Sum so the provider emits AVG/SUM over the same columns; SQL Server's AVG(int) truncation and SUM over an empty or all-NULL set returning NULL are preserved (BulkQuantity projected as int?, ParentSum as int?).",
    "FindBusyProducts expresses the HQL HAVING as a filter over the grouped projection (SELECT ... GROUP BY ... then a WHERE on the computed average); the row set is identical to HAVING AVG(...) > 5.",
    "CLR result types of aggregates follow the LINQ provider (Average -> double, Sum(int?) -> int?) and may differ in CLR type, though not in value, from what Hibernate's avg/sum return (typically double/long).",
    "ShopDepartment.ParentDepartmentId is insert=\"false\" update=\"false\" in NHibernate; EF Core has no read-only scalar flag, so it is mapped as a normal scalar and also serves as the foreign key of the Parent navigation via [ForeignKey(nameof(ParentDepartmentId))].",
    "No navigation properties are added beyond ShopDepartment.Parent, matching the input entities: the foreign keys of ShopOrders, ShopOrderLines, ShopOrderLineAllocations and ShopProductLinks stay plain columns and no relationships are modelled for them (no query needs them).",
    "Store types mirror the DDL where they are not the convention default: Sku as varchar(32) and both UnitPrice columns as decimal(18,4) through [Column(TypeName = ...)]; no query reads them, so this only records the database shape. PlacedAt is left to the default DateTime mapping (datetime2), the column being datetime2(3).",
    "The [Serializable] attributes on the NHibernate entity classes carry no mapping meaning and were dropped; property names, types and virtual modifiers are unchanged.",
    "Composite keys use [PrimaryKey(...)] from Microsoft.EntityFrameworkCore, single keys [Key]; identity for ShopCustomers.CustomerId (generator identity) and DatabaseGeneratedOption.None for the assigned generators.",
    "No SqlQuery files were needed: every query is expressible as LINQ over the mapped entity sets."
  ]
}
```