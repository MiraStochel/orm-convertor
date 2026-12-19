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

FILE: FindCorrelatedExistsWithAJoin.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCorrelatedExistsWithAJoinQuery
{
    public static IQueryable<ShopOrderLine> FindCorrelatedExistsWithAJoin(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>().Where(ol =>
            ctx.Set<ShopOrderLineAllocation>().Any(a =>
                a.CompanyId == ol.CompanyId
                && a.OrderId == ol.OrderId
                && a.LineNumber == ol.LineNumber
                && ctx.Set<ShopOrder>().Any(o =>
                    o.CompanyId == a.CompanyId
                    && o.OrderId == a.OrderId
                    && o.CustomerId > 1)));
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated by the interface; not verified by the model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written literally as the Schema argument of every [Table] attribute and in no other place, since no SQL text is embedded.",
    "The ShopMapper.xml resultMaps are carried by the entity attributes (column names, keys, types); they define no query, so they produce no query file.",
    "Java types map as: Integer to int for NOT NULL columns and int? for nullable ones; int to int; boolean to bool (BIT NOT NULL); String to string, with NVARCHAR nullability taken from the table; BigDecimal to decimal with decimal(18,4) column type.",
    "Column type names are given by TypeName where SQL Server type is not the EF default: datetime2(3) for PlacedAt, decimal(18,4) for prices, varchar(32) for Sku.",
    "Entity class and property names are kept as in the input; the C# property names equal the column names, so no [Column] names are needed.",
    "CustomerId in ShopCustomers is an IDENTITY column and is marked DatabaseGenerated Identity; all other key columns are marked DatabaseGenerated None because the tables define no identity on them.",
    "Composite keys use the class-level [PrimaryKey] attribute in the column order of the primary key constraints; single keys use [Key].",
    "No navigation properties are declared, so foreign keys (including the self-reference of ShopDepartments) are not modelled; the queries need none of them.",
    "The entity classes contain no collections or navigations, so no relationship configuration is required of the caller.",
    "The SQL of FindCorrelatedExistsWithAJoinMapper.xml is translated to LINQ, so no SqlQuery file is produced.",
    "EXISTS with an INNER JOIN and a correlated predicate is translated to nested Any calls; because ShopOrders has primary key (CompanyId, OrderId), the join yields at most one row per allocation, so the nested form returns the same rows.",
    "The query class is named FindCorrelatedExistsWithAJoinQuery because a static class cannot share its name with a member method.",
    "The query takes no parameters beyond DbContext ctx, as the source query has no parameters.",
    "The using directive for System is omitted in every file because the caller supplies the implicit System, System.Collections.Generic and System.Linq usings.",
    "The entity files and the query file were not compiled or run; the translation is written by reading the input only."
  ]
}
```