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

public static class FindCountOverDistinctValuesQuery
{
    public sealed class FindCountOverDistinctValuesRow
    {
        public int ProductId { get; set; }

        public int Orders { get; set; }
    }

    public static IQueryable<FindCountOverDistinctValuesRow> FindCountOverDistinctValues(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new FindCountOverDistinctValuesRow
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
  "model": "Claude, by Anthropic (specific model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is findCountOverDistinctValues; its MyBatis resultType ShopOrderLine maps only ProductId, so the EF Core query returns a projection with ProductId and Orders, as the task specifies. The projection is a nested public class FindCountOverDistinctValuesRow inside the static query class; it is not an entity and is not registered.",
    "ProductId is int and Orders is int, matching the INT column and SQL COUNT result type.",
    "COUNT(DISTINCT ol.OrderId) counts distinct OrderId values across all CompanyId values, because the SQL groups only by ProductId. The LINQ Select(OrderId).Distinct().Count() inside GroupBy reproduces this, and EF Core 10 is expected to translate it to COUNT(DISTINCT ...) over the same grouping.",
    "Entity classes keep the Java class names and property names. Java Integer NOT NULL columns map to int, nullable columns (ShopDepartments.ParentDepartmentId, ShopCustomers.Notes, ShopOrderLineAllocations.Notes) map to int? or string?, boolean maps to bool, BigDecimal maps to decimal, LocalDateTime maps to DateTime.",
    "ShopCustomers.CustomerId is an IDENTITY column and is marked DatabaseGenerated Identity. ShopProducts.ProductId, ShopDepartments.DepartmentId and ShopProductLinks.LinkId have no IDENTITY in the DDL and are marked DatabaseGenerated None.",
    "Composite primary keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations are declared with the PrimaryKey attribute in the column order of the DDL.",
    "Foreign keys are not mapped as navigation properties, since no fluent configuration is allowed and the query does not need them. Relationship metadata is therefore absent from the model, which does not change the rows returned by the query.",
    "Sku is VARCHAR(32), so it carries Column(TypeName = \"varchar(32)\") in addition to MaxLength(32); other string columns are NVARCHAR, so MaxLength alone gives the right store type. Decimal columns use TypeName decimal(18,4) and PlacedAt uses datetime2(3).",
    "NOT NULL string properties are declared non-nullable with the null-forgiving initializer and carry Required; nullable string properties are string?.",
    "The resultMap elements of ShopMapper.xml describe mappings only and are not queries, so they produce no query files; the entity classes they map are translated as entities.",
    "Only the LINQ query is used, so no SqlQuery file was produced.",
    "The schema placeholder {{schema}} is written in every Table attribute as the schema argument, as the rules require.",
    "The result order is not compared, so the query carries no OrderBy."
  ]
}
```