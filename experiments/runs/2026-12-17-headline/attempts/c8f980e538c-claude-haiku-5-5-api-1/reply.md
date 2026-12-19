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

public static class FindCorrelatedExistsWithAJoinQueries
{
    public static IQueryable<ShopOrderLine> FindCorrelatedExistsWithAJoin(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();
        IQueryable<ShopOrderLineAllocation> allocations = ctx.Set<ShopOrderLineAllocation>();
        IQueryable<ShopOrder> orders = ctx.Set<ShopOrder>();

        return lines.Where(ol => allocations.Any(a =>
            a.CompanyId == ol.CompanyId
            && a.OrderId == ol.OrderId
            && a.LineNumber == ol.LineNumber
            && orders.Any(o =>
                o.CompanyId == a.CompanyId
                && o.OrderId == a.OrderId
                && o.CustomerId > 1)));
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The one query, findCorrelatedExistsWithAJoin, is translated to LINQ rather than FromSqlRaw, so no SqlQuery file is produced.",
    "The EXISTS over an INNER JOIN is translated as nested Any: ShopOrders has the primary key (CompanyId, OrderId), so the join matches at most one order per allocation and the existence test is unchanged.",
    "The query class is named FindCorrelatedExistsWithAJoinQueries because a C# member cannot have the same name as its enclosing type; the method keeps the source name.",
    "The DbSet sources are held in local IQueryable variables captured by the lambdas; the assumption is that EF Core 10 translates them as query roots.",
    "The ShopMapper.xml resultMaps are not written as files: their column-to-property mappings are carried by the entity attributes (property names equal column names).",
    "The Java classes are translated to entity classes with the same names; the entities are mapped to the tables ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks, which are the plural table names of the SQL DDL.",
    "Java Integer and boolean fields are mapped by the database nullability: NOT NULL columns become non-nullable int, bool and string; NULL columns become int?, string?.",
    "Non-identity primary keys are marked DatabaseGenerated(None) so EF Core does not treat integer keys as identity; ShopCustomers.CustomerId is the only identity column.",
    "Composite keys use the [PrimaryKey] attribute with the key properties in the order of the SQL primary key constraint.",
    "Foreign keys are kept as scalar properties; no navigation properties or relationship configuration are written, because the translation has no DbContext and the query needs none.",
    "DECIMAL(18,4), DATETIME2(3) and VARCHAR(32) are set through Column TypeName; NVARCHAR lengths are set through MaxLength.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types.",
    "The row order is not compared, as the caller states; the entity read covers the seven selected columns of ShopOrderLines."
  ]
}
```