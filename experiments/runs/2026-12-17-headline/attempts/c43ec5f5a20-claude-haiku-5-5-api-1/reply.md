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
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(255)]
    public virtual string Name { get; set; } = null!;

    [MaxLength(255)]
    public virtual string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    [Column(TypeName = "datetime")]
    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(255)]
    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    [Column(TypeName = "decimal(19,5)")]
    public virtual decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int AllocationId { get; set; }

    public virtual int AllocatedQuantity { get; set; }

    [MaxLength(255)]
    public virtual string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(255)]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(255)]
    [Column(TypeName = "varchar(255)")]
    public virtual string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(19,5)")]
    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int DepartmentId { get; set; }

    public virtual int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(255)]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LinkId { get; set; }

    public virtual int FromProductId { get; set; }

    public virtual int ToProductId { get; set; }
}
```

FILE: FindSubqueryAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindSubqueryAsTheRightSideOfInQuery
{
    public static IQueryable<ShopOrderLine> FindSubqueryAsTheRightSideOfIn(DbContext ctx)
    {
        IQueryable<int> expensiveProductIds = ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 100)
            .Select(p => p.ProductId);

        return ctx.Set<ShopOrderLine>()
            .Where(ol => expensiveProductIds.Contains(ol.ProductId));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping file Shop.hbm.xml is translated into data annotations and [PrimaryKey] attributes on the classes in Shop.cs; it has no separate output file.",
    "All entity classes stay in one file, Shop.cs, with the same namespace Shop, and every class is a public entity type; no class is marked Owned, ComplexType or NotMapped.",
    "Every table is written in the schema {{schema}} through the Schema argument of [Table].",
    "Column names equal property names in the input, so no [Column] name arguments are needed.",
    "ShopCustomer.CustomerId is an identity column (generator identity); ShopProduct, ShopDepartment and ShopProductLink keys are assigned, so they carry DatabaseGenerated None; composite keys also carry DatabaseGenerated None on each key part.",
    "Composite keys are declared with [PrimaryKey] on the class, using string property names.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; nullable properties are declared with ? as in the input.",
    "Column type and length attributes (decimal(19,5) for decimals, datetime for DateTime, varchar(255) for AnsiString Sku, 255 for strings) follow NHibernate 5 defaults for mappings without explicit lengths. They affect only schema metadata, not the rows read by the query, because the tables already exist.",
    "The HQL query is translated to LINQ: the subquery over ShopProduct with UnitPrice > 100 is a Select of ProductId, and the outer Where uses Contains, which EF Core translates to an IN subquery.",
    "The query class is named FindSubqueryAsTheRightSideOfInQuery because a C# member cannot have the same name as its enclosing class; the method keeps the name FindSubqueryAsTheRightSideOfIn.",
    "The query returns tracked whole ShopOrderLine entities with no ordering, which matches the HQL query; the caller does not compare row order.",
    "No SqlQuery file is produced, because the query is written in LINQ rather than as raw SQL.",
    "The HQL literal 100 is compared with a decimal column; EF Core passes it as a decimal parameter, which gives the same comparison as the HQL query."
  ]
}
```