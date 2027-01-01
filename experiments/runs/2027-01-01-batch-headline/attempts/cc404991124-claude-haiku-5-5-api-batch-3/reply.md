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
    public int CustomerId { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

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
    public int ProductId { get; set; }

    [Required]
    public string ProductName { get; set; } = null!;

    [Required]
    public string Sku { get; set; } = null!;

    public decimal UnitPrice { get; set; }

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
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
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
    public static IQueryable<ShopDepartment> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>().Where(d =>
            !ctx.Set<ShopDepartment>().Any(c =>
                c.DepartmentId > d.DepartmentId
                && (c.ParentDepartmentId == null || d.DepartmentId >= c.ParentDepartmentId)));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact model version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL 'd.DepartmentId < all (subquery)' keeps a row only when every subquery comparison is TRUE. A comparison is not TRUE when the subquery value is NULL or when d.DepartmentId >= that value. An empty subquery keeps the row. The LINQ therefore is NOT EXISTS over departments c with c.DepartmentId > d.DepartmentId and (c.ParentDepartmentId IS NULL or d.DepartmentId >= c.ParentDepartmentId). EXISTS is two-valued, so NULL handling matches the SQL ALL semantics.",
    "The query class is named FindResultQuery because a member cannot carry the name of its enclosing class; the method is FindResult, as the query is named in the input.",
    "The query returns tracked ShopDepartment entities with default tracking, since the input sets no no-tracking behaviour.",
    "Every entity class has a [Table] attribute with the schema placeholder {{schema}} and the table name of the input mapping. Column names equal property names, so no [Column] attribute is written; the EF Core conventions map them.",
    "ShopCustomer.CustomerId is an identity column, marked DatabaseGenerated Identity. All other keys are assigned by the application, so they are marked DatabaseGenerated None, which also prevents EF Core from treating the single int key as identity.",
    "Composite keys use the class-level [PrimaryKey] attribute in the order of the composite-id of the mapping: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId).",
    "The mapping declares no foreign keys, so the entities have no navigation properties.",
    "Non-nullable reference properties of the input are kept non-nullable and initialised with null! to avoid nullable warnings; nullable ones (Notes, and the Notes of ShopOrderLineAllocation) are string?. ParentDepartmentId is int?, as the mapping has no not-null on it.",
    "No column type, precision or scale is declared, because the tables exist and no schema is generated. The decimal UnitPrice columns are read as decimal, and the AnsiString Sku column is read as string.",
    "The entity files are one file per class, and the query file uses no System.Linq directive, because the caller supplies the implicit using.",
    "The input's boolean, DateTime and string properties map to bool, DateTime and string without attributes, because the mapping adds no constraint beyond not-null, and the not-null constraints are expressed with [Required] on strings only."
  ]
}
```