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
using Microsoft.EntityFrameworkCore;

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
    [Unicode(false)]
    [Column("Sku")]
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
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        // Hibernate renders concat() with the + operator on SQL Server, so a NULL
        // argument makes the whole value NULL; EF Core would turn it into ''.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Notes == null
                    ? null
                    : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        // The grouping has at most one group per product; without a matching line
        // there is no group and the value is null, as with the aggregate of the source.
        return ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 20m)
            .Select(p => new
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Descriptions = ctx.Set<ShopOrderLine>()
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 2)
                    .GroupBy(ol => ol.ProductId)
                    .Select(g => string.Join("; ", g.OrderBy(ol => ol.LineNumber).Select(ol => ol.Description)))
                    .FirstOrDefault()
            });
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        // Sum() yields 0 for a group with only nulls, SQL's sum() yields NULL.
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(d => d.ParentDepartmentId != null) == 0
                    ? (long?)null
                    : g.Sum(d => (long?)d.ParentDepartmentId)
            });
    }
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        // Hibernate renders concat() with the + operator on SQL Server: with NULL
        // notes the operand of LIKE is NULL and the customer is left out.
        return ctx.Set<ShopCustomer>()
            .Where(c => c.Notes != null
                && EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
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

public static class FindAllocationNotesQuery
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        // string_agg() skips nulls and yields NULL when every value is null;
        // string.Join() would keep nulls as empty strings and never yield null.
        return ctx.Set<ShopOrderLineAllocation>()
            .GroupBy(a => new { a.CompanyId, a.OrderId, a.LineNumber })
            .Select(g => new
            {
                CompanyId = g.Key.CompanyId,
                OrderId = g.Key.OrderId,
                LineNumber = g.Key.LineNumber,
                Notes = g.Count(a => a.Notes != null) == 0
                    ? null
                    : string.Join("; ", g.Where(a => a.Notes != null).OrderBy(a => a.AllocationId).Select(a => a.Notes))
            });
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        // Without links the sum of the source is NULL and the product is left out;
        // Sum() would yield 0, so the existence of a link is tested as well.
        return ctx.Set<ShopProduct>()
            .Where(p => ctx.Set<ShopProductLink>().Any(l => l.FromProductId == p.ProductId)
                && p.ProductId >= ctx.Set<ShopProductLink>()
                    .Where(l => l.FromProductId == p.ProductId)
                    .Sum(l => l.LinkId))
            .Select(p => new
            {
                ProductId = p.ProductId
            });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        // Hibernate renders concat() with the + operator on SQL Server: with NULL
        // notes it is NULL, and the coalesce of the source falls back to the name.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = c.Notes == null
                    ? c.Name
                    : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied by the interface about how to state time estimates (my writing speed); it has no bearing on the translation and was not used"
  ],
  "assumptions": [
    "I compiled and ran nothing myself; the statements about the SQL that Hibernate and EF Core generate come from my own knowledge and from the check result given in the message.",
    "Hibernate's SQL Server dialect renders HQL concat() with the + operator, so with CONCAT_NULL_YIELDS_NULL on a NULL argument makes the whole result NULL. This is inferred from the check, in which the three queries that treated NULL as an empty string returned other rows. Label is therefore null for a customer without notes, FindCustomersByLabel leaves such a customer out, and DisplayName falls back to Name.",
    "EF Core replaces a nullable operand of a string concatenation by an empty string, so the NULL case is tested explicitly in these three queries.",
    "Hibernate renders listagg() as string_agg() ... within group (order by ...), which skips nulls and returns NULL when there is no non-null value. FindAllocationNotes and FindProductLineDescriptions reproduce this.",
    "FindProductLineDescriptions orders by LineNumber only, as the source does. Where lines of different orders for the same product share a LineNumber, their relative order is undefined in both the source and the translation; no tie-breaker was added.",
    "sum() over an Integer attribute is a Long in Hibernate, so ParentSum is a long?; it is null for a group whose ParentDepartmentId values are all null.",
    "In FindProductsAtOrAboveLinkSum a product without links is excluded, because the sum of the source is NULL there.",
    "The nested id classes OrderLineId and OrderLineAllocationId were replaced by [PrimaryKey], since the caller would otherwise register them as entity types.",
    "The private Java fields became public properties with the same names, including the lower-case navigation 'parent'. ParentDepartmentId is the foreign key property of that navigation, so it is writable in EF Core although the input marks it insertable = false, updatable = false.",
    "Lengths, the non-Unicode type of Sku and the decimal precision were taken from the table definitions.",
    "ShopOrders has no entity class in the input and is not used by any query, so it was not mapped."
  ]
}
```