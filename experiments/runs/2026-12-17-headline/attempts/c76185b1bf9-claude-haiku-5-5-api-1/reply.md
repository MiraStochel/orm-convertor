FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CustomerId { get; set; }

    public string? Name { get; set; }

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

    public int? CustomerId { get; set; }

    public DateTime? PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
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

    public int? ProductId { get; set; }

    public string? Description { get; set; }

    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }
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

    public string? ProductName { get; set; }

    public string? Sku { get; set; }

    public decimal? UnitPrice { get; set; }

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

    public string? Name { get; set; }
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

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindDistinctProjection.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDistinctProjectionQuery
{
    public sealed class Row
    {
        public int? ProductId { get; set; }
    }

    public static IQueryable<Row> FindDistinctProjection(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new Row { ProductId = ol.ProductId })
            .Distinct();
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
    "Table names other than ShopOrderLines are not given in the input; they are assumed to be the plural of the Java class names: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. ShopOrderLines is taken from the SQL of FindDistinctProjectionMapper.xml.",
    "Every table is in schema {{schema}}, written in each [Table] attribute.",
    "Column names equal the property names, since the resultMap column and property names are identical and no other column names are given.",
    "Primary keys are taken from the id elements of ShopMapper.xml: ShopCustomer.CustomerId; ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); ShopProduct.ProductId; ShopDepartment.DepartmentId; ShopProductLink.LinkId.",
    "Key properties are non-nullable int, and key columns are marked DatabaseGeneratedOption.None so that EF Core never generates key values; this affects writes only and the translation performs none.",
    "Java primitives (int, boolean) map to non-nullable C# types. Java object types (Integer, String, BigDecimal, LocalDateTime) map to nullable C# types, because the input gives no nullability constraints.",
    "LocalDateTime maps to DateTime, and BigDecimal maps to decimal with no explicit TypeName; the column types are assumed to be datetime2 and a decimal type, and EF Core's default decimal mapping applies. Reads are unaffected.",
    "No foreign keys, navigations or Required/MaxLength constraints are configured, because the input does not state any.",
    "ShopMapper.xml contains only resultMap definitions and no statements; it is translated into the entity mapping attributes and produces no query file.",
    "FindDistinctProjection is translated to LINQ rather than FromSqlRaw, so no SqlQuery file is written. It produces SELECT DISTINCT over ProductId of ShopOrderLines, which returns the same rows as the source query.",
    "The projection type is the nested public class FindDistinctProjectionQuery.Row with a nullable int ProductId, because the source Integer column can be NULL. It is nested in the query class and lies outside the entity files, so it is not registered as an entity type.",
    "The query method returns IQueryable<Row> and does not run the query, as the rules require."
  ]
}
```