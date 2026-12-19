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
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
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
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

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
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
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
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindQuantifiedComparisonOverAnyMapper.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindQuantifiedComparisonOverAnyMapper
{
    public static IQueryable<ShopDepartment> findQuantifiedComparisonOverAny(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        return departments.Where(d =>
            departments.Any(c =>
                c.ParentDepartmentId == d.DepartmentId
                && d.ParentDepartmentId < c.DepartmentId));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is translated to LINQ, so no SqlQuery file is produced. The condition 'x < SOME (subquery)' is read as 'there exists a child row c with c.ParentDepartmentId = d.DepartmentId and d.ParentDepartmentId < c.DepartmentId'. A NULL ParentDepartmentId makes the comparison unknown in SQL and false in C#, so such rows are excluded in both.",
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produces no query file. Its column-to-property mappings are encoded in the entity attributes: the key columns become [Key] or [PrimaryKey], and the other columns keep their names.",
    "Each Java class maps to one entity class with the same name, in namespace Shop, with [Table(..., Schema = \"{{schema}}\")].",
    "Composite keys use [PrimaryKey] on the class, as the brief requires. Single keys use [Key].",
    "ShopCustomers.CustomerId is IDENTITY and is marked DatabaseGeneratedOption.Identity. ShopProducts.ProductId, ShopDepartments.DepartmentId and ShopProductLinks.LinkId have no IDENTITY in the DDL and are marked DatabaseGeneratedOption.None.",
    "Nullability follows the DDL: NOT NULL columns map to non-nullable properties and NULL columns to nullable ones (ParentDepartmentId is int?, Notes and the allocation Notes are string?). The Java Integer types are therefore not carried over as nullable, because the DDL forbids NULL for those columns.",
    "Non-nullable string properties are initialised with null! to satisfy nullable reference types. They are marked [Required], which matches their NOT NULL columns.",
    "Column type details are kept: DATETIME2(3) as datetime2(3), DECIMAL(18,4) as decimal(18,4), VARCHAR(32) as varchar(32), and string lengths as MaxLength.",
    "No navigation properties and no foreign-key configuration are generated. The query does not need them, and the caller registers the entity types without relationships.",
    "The query method keeps the input's camelCase name findQuantifiedComparisonOverAny, and its class is named FindQuantifiedComparisonOverAnyMapper after the source mapper namespace. Rule 5 requires keeping the input's names. The file is named FindQuantifiedComparisonOverAnyMapper.cs.",
    "The query uses a local variable for ctx.Set<ShopDepartment>(), so EF Core treats the inner set as a query root rather than as a client-evaluated expression. The result is the same.",
    "The query's using directive lists only Microsoft.EntityFrameworkCore. System.Linq is not repeated, because it is an implicit using of the caller."
  ]
}
```