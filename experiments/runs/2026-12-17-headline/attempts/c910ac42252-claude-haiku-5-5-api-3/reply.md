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
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}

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
    public string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = string.Empty;
}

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

FILE: FindSubqueryAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindSubqueryAsTheRightSideOfInQueries
{
    public static IQueryable<ShopOrderLine> FindSubqueryAsTheRightSideOfIn(DbContext ctx)
    {
        IQueryable<int> productIds = ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 100m)
            .Select(p => p.ProductId);

        return ctx.Set<ShopOrderLine>()
            .Where(ol => productIds.Contains(ol.ProductId));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes are kept in one entity file, Shop.cs, in the namespace Shop; each class carries its [Table] attribute with Schema = \"{{schema}}\".",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use a class-level [PrimaryKey] with the composite key columns in the order of the source mapping; ShopCustomer uses an identity [Key]; ShopProduct, ShopDepartment and ShopProductLink use [Key] with DatabaseGenerated None because their generator is assigned.",
    "Foreign keys are present in the database but not mapped as navigation properties, since the query needs only scalar properties and the input has no navigations.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the Required and MaxLength attributes follow the database column definitions.",
    "Decimal columns are mapped with TypeName decimal(18,4) and the Sku column with varchar(32), so the types match the database rather than the EF Core defaults. DateTime2(3) is mapped as datetime2(3).",
    "The HQL in-subquery is translated as a LINQ Contains over an IQueryable<int> projection, which EF Core renders as an IN subquery on the database side.",
    "The literal 100 in the HQL comparison is written as the decimal literal 100m to match the decimal UnitPrice property.",
    "The query file is named FindSubqueryAsTheRightSideOfIn.cs, its class is FindSubqueryAsTheRightSideOfInQueries, and the method FindSubqueryAsTheRightSideOfIn keeps the name of the source query. No raw SQL is used, so no SqlQuery file is included.",
    "The query returns tracked entities of ShopOrderLine, as the source HQL query does; no AsNoTracking is applied.",
    "The self-referencing foreign key of ShopDepartments and the foreign keys of ShopProductLinks are not configured in the entities, since they do not affect the rows returned by the query."
  ]
}
```