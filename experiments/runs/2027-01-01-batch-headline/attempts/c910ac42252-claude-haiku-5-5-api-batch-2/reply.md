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
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public virtual string Name { get; set; } = null!;

    [MaxLength(400)]
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Table("ShopOrderLines", Schema = "{{schema}}")]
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
    [MaxLength(200)]
    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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

    [MaxLength(400)]
    public virtual string? Notes { get; set; }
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
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public virtual string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }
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
    public virtual int DepartmentId { get; set; }

    public virtual int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public virtual string Name { get; set; } = null!;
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
    public virtual int LinkId { get; set; }

    public virtual int FromProductId { get; set; }

    public virtual int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        var expensiveProductIds = ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 100m)
            .Select(p => p.ProductId);

        return ctx.Set<ShopOrderLine>()
            .Where(ol => expensiveProductIds.Contains(ol.ProductId));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each public class of the input Shop.cs is written to its own entity file; every class keeps its name, property names and the namespace Shop.",
    "Every table is mapped with [Table(name, Schema = \"{{schema}}\")]; column names equal property names, so no [Column] name is given.",
    "ShopCustomers.CustomerId is an IDENTITY key; it is marked Identity explicitly.",
    "ShopProducts, ShopDepartments and ShopProductLinks have assigned keys; their key properties are marked DatabaseGenerated None.",
    "The composite keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations are declared with [PrimaryKey] on the class, in the column order of the primary constraints; their key properties are marked DatabaseGenerated None. No [Key] attribute is used on them.",
    "Foreign keys are not mapped as navigation properties, because the input entities have none and the task asks for attributes only; the database foreign keys are left as they are and are not read by the queries.",
    "Decimal columns are declared decimal(18,4) with [Column(TypeName)], because the default EF Core mapping of decimal is decimal(18,2).",
    "ShopProducts.Sku (VARCHAR(32), AnsiString in the hbm file) is declared varchar(32) with [Column(TypeName)] and [MaxLength(32)].",
    "ShopOrders.PlacedAt (DATETIME2(3)) is declared datetime2(3) with [Column(TypeName)].",
    "Non-nullable string properties are marked [Required] with the NVARCHAR length from the table definition; nullable string properties carry [MaxLength] only. Properties are initialised with null! to keep the nullable build free of warnings.",
    "The HQL query FindResult is translated to a LINQ query: the inner select becomes a DbSet<ShopProduct> query filtered by UnitPrice > 100m and projected to ProductId, and the outer query is filtered by Contains on ProductId, which EF Core translates to an IN subquery. The literal 100 of the HQL is taken as a decimal comparison against the decimal UnitPrice.",
    "The query method returns IQueryable<ShopOrderLine> and does not run the query; the result is tracked, as the caller specifies, and no AsNoTracking is applied.",
    "The query class is named FindResultQuery, since the method name FindResult is kept; the class is not an entity type.",
    "The HQL file is not translated to an SqlQuery file, because the query is written in LINQ."
  ]
}
```