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
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    [Column("Notes")]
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

    [Required]
    [MaxLength(100)]
    [Column("Name")]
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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindWindowAggregate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindWindowAggregateQueries
{
    public static IQueryable FindWindowAggregate(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return lines
            .Select(ol => new
            {
                ol.ProductId,
                ol.LineNumber,
                ol.UnitPrice,
                AveragePrice = lines
                    .Where(x => x.ProductId == ol.ProductId)
                    .Average(x => x.UnitPrice)
            })
            .Where(a => a.UnitPrice > a.AveragePrice);
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL window-function query is translated to LINQ instead of SQL: the AVG OVER (PARTITION BY ProductId) is expressed as a correlated scalar subquery AVG(UnitPrice) over ShopOrderLines with the same ProductId. Both compute the same AVG over the same rows, so the filter UnitPrice > AveragePrice selects the same rows. No SqlQuery file is needed.",
    "The method FindWindowAggregate is in the class FindWindowAggregateQueries, because a C# member cannot have the same name as its enclosing class.",
    "The return type is the non-generic IQueryable, since the projection is an anonymous type; no DTO class is added. Members are named ProductId, LineNumber, UnitPrice and AveragePrice as required.",
    "The projection's AveragePrice is the AVG result (decimal with scale 4 as SQL Server computes it) and is not cast to decimal(38,6); the cast only widens the scale, so the numeric values and the filter result are the same.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with [PrimaryKey] on the class, in the order of the JPQL IdClass fields. The nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are dropped because EF Core does not need them.",
    "[DatabaseGenerated(DatabaseGeneratedOption.None)] is set on every key except ShopCustomer.CustomerId, because the tables define no IDENTITY on them and EF Core would otherwise assume identity for integer keys.",
    "Only ShopCustomers.CustomerId is IDENTITY; it is marked DatabaseGeneratedOption.Identity, matching the Java @GeneratedValue(IDENTITY).",
    "Column types are fixed with TypeName where the default mapping differs from the table definition: decimal(18,4) for UnitPrice, varchar(32) for Sku and datetime2(3) for PlacedAt.",
    "Java LocalDateTime maps to DateTime and boolean to bool; Java Integer fields that the database declares NOT NULL map to int, while nullable columns map to int? or string? with nullable reference types.",
    "Non-null string properties are initialised with string.Empty to satisfy nullable reference types.",
    "No navigation properties or foreign-key configuration are added; the input has none and the foreign keys in the database are not needed for mapping.",
    "The Java JPA table and column annotations are mapped to [Table] with the schema placeholder and to [Column] with the same names; property names are kept as in the Java fields.",
    "Entity classes carry only the attributes they use; the DbContext and all configuration are left to the caller, as required."
  ]
}
```