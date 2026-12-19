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
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey("CompanyId", "OrderId")]
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
[Table("ShopOrderLines", Schema = "{{schema}}")]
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
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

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

[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
    public string Name { get; set; } = string.Empty;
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

FILE: FindDistinctProjection.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDistinctProjectionQuery
{
    public static IQueryable FindDistinctProjection(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new { ol.ProductId })
            .Distinct();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written unchanged as the Schema value of every [Table] attribute and in no other place, because the query file uses ctx.Set<T>() and needs no schema text.",
    "Every Java field declared as Integer is mapped to int, because the corresponding SQL columns are NOT NULL; only Notes (ShopCustomer, ShopOrderLineAllocation) and ParentDepartmentId (ShopDepartment) are nullable and are mapped to string? or int?.",
    "boolean maps to bool, LocalDateTime maps to DateTime with [Column(TypeName = \"datetime2(3)\")], and BigDecimal maps to decimal with [Column(TypeName = \"decimal(18,4)\")] to match DECIMAL(18,4) exactly.",
    "Sku is VARCHAR(32) in the database, so it is mapped with [Column(TypeName = \"varchar(32)\")] to avoid the nvarchar default.",
    "Non-nullable string properties carry [Required] and are initialised to string.Empty to avoid nullable warnings; nullable ones carry no [Required].",
    "CustomerId of ShopCustomer is an IDENTITY key and is marked DatabaseGeneratedOption.Identity; the other single-column keys are not identity columns and are marked DatabaseGeneratedOption.None so that the EF Core integer-key convention does not treat them as generated.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with [PrimaryKey] of Microsoft.EntityFrameworkCore, in the column order of the primary key constraints; their key members carry DatabaseGeneratedOption.None.",
    "No navigation properties and no foreign-key configuration are added, because the input Java classes have none and the only query reads scalar columns; the foreign-key constraints remain in the database only.",
    "The ShopMapper.xml resultMap elements have no queries of their own, so they produce no query files; their column-to-property mapping is covered by the entity property names and the column names, which are identical.",
    "The FindDistinctProjectionMapper.xml query is translated to LINQ instead of FromSqlRaw, so no SqlQuery file is needed. The projection is new { ol.ProductId } followed by Distinct(), which EF Core translates to SELECT DISTINCT over ShopOrderLines.",
    "The method FindDistinctProjection returns the non-generic IQueryable, because its element type is an anonymous type; the enclosing class is named FindDistinctProjectionQuery, since C# forbids a member having the same name as its enclosing type.",
    "The mapper namespace Shop.ShopMapper and the Java package Shop are both mapped to the C# namespace Shop, and all files use file-scoped namespaces.",
    "The query is not run by the translation; the caller runs it and compares rows, with order ignored as stated in the task."
  ]
}
```