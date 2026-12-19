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

FILE: FindCountOverDistinctValues.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCountOverDistinctValuesMapper
{
    public static IQueryable FindCountOverDistinctValues(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Orders = g.Select(ol => ol.OrderId).Distinct().Count()
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMaps and no queries; its column-to-property mappings are carried by the data annotations of the entity classes, so no separate query or SQL file was written for it.",
    "Entity classes are mapped by data annotations only. No navigation properties and no foreign-key attributes are written, because the query does not need them; the foreign keys stay in the database unchanged.",
    "Composite keys use the PrimaryKey attribute of Microsoft.EntityFrameworkCore with the property names in key order. Single-column keys use Key, with DatabaseGenerated Identity for ShopCustomers.CustomerId and DatabaseGenerated None for ShopProducts, ShopDepartments and ShopProductLinks, since those tables have no IDENTITY column.",
    "Java Integer and int map to int for NOT NULL columns and to int? for the nullable ParentDepartmentId; Java String maps to string, and to string? for nullable Notes columns; Java boolean maps to bool; Java BigDecimal maps to decimal.",
    "Non-nullable string properties are initialised with null! to satisfy nullable reference types without changing the mapping.",
    "Column types that differ from the EF Core default are given by TypeName: DATETIME2(3), DECIMAL(18,4) and VARCHAR(32). String length limits are given by MaxLength; required columns by Required.",
    "Property and class names follow the input; column names equal property names, so no Column name attribute is needed.",
    "The query is written in LINQ. It counts DISTINCT OrderId over all CompanyId values, as the SQL does, and groups by ProductId only. The grouping is assumed to translate to COUNT(DISTINCT ...) in SQL Server, as EF Core supports for Distinct().Count() inside GroupBy.",
    "The source resultType is ShopOrderLine, but the SQL returns only ProductId and Orders. The translation returns the projection with the members ProductId and Orders, as the caller requires; MyBatis would have returned ShopOrderLine objects with only ProductId set.",
    "The method returns the non-generic IQueryable because its element type is an anonymous type; it does not execute the query.",
    "The query class is named FindCountOverDistinctValuesMapper, after the source mapper namespace, and it lives in its own file FindCountOverDistinctValues.cs; the using for System.Linq is omitted because the caller supplies it as an implicit using.",
    "Entity files are named after their classes, one class per file, and each carries only the using directives it needs.",
    "No tools, sources or extra context were used; the output was written from this message alone."
  ]
}
```