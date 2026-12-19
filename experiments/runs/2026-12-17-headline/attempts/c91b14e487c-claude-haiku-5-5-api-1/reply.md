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
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    public int CompanyId { get; set; }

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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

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

FILE: FindCountOverDistinctValues.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCountOverDistinctValuesQuery
{
    public sealed class Row
    {
        public int? ProductId { get; set; }

        public int Orders { get; set; }
    }

    public static IQueryable<Row> FindCountOverDistinctValues(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new Row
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
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopOrderLines is named by the input (in the SQL); the other table names are assumed to be the plural of the class names: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Column names equal the property names, as the resultMap column attributes in ShopMapper.xml indicate.",
    "Java Integer, String, BigDecimal and LocalDateTime are nullable and map to int?, string?, decimal? and DateTime?; Java int and boolean map to non-nullable int and bool.",
    "Primary keys are the id elements of the resultMaps: CustomerId, ProductId, DepartmentId and LinkId are single keys with [Key]; the composite keys use the class-level [PrimaryKey] attribute.",
    "Single-column keys are declared [DatabaseGenerated(DatabaseGeneratedOption.None)], so no identity column is assumed.",
    "ShopMapper.xml contains only resultMaps and no statements, so it yields no query files; its mappings are expressed by the entity attributes.",
    "The source query's resultType is ShopOrderLine, which has no Orders property; MyBatis would ignore the Orders column. The translation instead returns a projection with ProductId and Orders, as the caller's contract requires.",
    "The query is written in LINQ, not as FromSqlRaw/SqlQueryRaw, so no SqlQuery file is needed. EF Core is expected to translate g.Select(ol => ol.OrderId).Distinct().Count() inside GroupBy to COUNT(DISTINCT OrderId).",
    "COUNT(DISTINCT OrderId) counts distinct OrderId across all companies, as the SQL does; CompanyId is not part of the count.",
    "The projection class Row is nested in the static class FindCountOverDistinctValuesQuery so that the file contains one public static class; the nested class is not an entity file and is therefore not registered.",
    "No navigation properties or foreign keys are declared, so CustomerId and ParentDepartmentId and the product link columns remain scalar properties.",
    "GROUP BY keeps a NULL ProductId group when that column is nullable, and the LINQ GroupBy does the same.",
    "The Java package Shop is used as the C# namespace Shop, and class and property names are kept unchanged."
  ]
}
```