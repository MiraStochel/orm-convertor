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
using System;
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

FILE: FindGroupingByAnExpressionQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindGroupingByAnExpressionQuery
{
    public static IQueryable FindGroupingByAnExpression(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId > 0)
            .GroupBy(o => new
            {
                PlacedYear = o.PlacedAt.Value.Year,
                o.CompanyId,
                KeyAccount = o.CustomerId == 1 ? 1 : 0
            })
            .Select(g => new
            {
                g.Key.PlacedYear,
                g.Key.CompanyId,
                g.Key.KeyAccount,
                OrderCount = g.Count()
            });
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
    "Only ShopOrders is named as a table in the input. The other table names are assumed to be the entity class names in plural: ShopCustomers, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Every database column has the same name as the Java field it maps to, so no [Column] attributes are needed.",
    "ShopMapper.xml contains only resultMaps. They are represented by the entity classes and their key definitions, and no query file is derived from it. Its primary keys are: ShopCustomer.CustomerId; ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); ShopProduct.ProductId; ShopDepartment.DepartmentId; ShopProductLink.LinkId.",
    "Single-column keys are declared with [Key] and [DatabaseGenerated(DatabaseGeneratedOption.None)]. Composite keys use the class-level [PrimaryKey] attribute with string property names, because the composite keys are only read here.",
    "Java Integer fields that are not part of a key map to nullable int (int?). Java primitive int and boolean fields map to non-nullable int and bool. Java String maps to string?, BigDecimal to decimal?, and LocalDateTime to DateTime? (datetime2).",
    "The nullability of the columns is not stated in the input. The choice above follows the Java types and is the assumption that keeps NULL values readable.",
    "No store type is given for the decimal columns, so EF Core's SQL Server default applies. This does not change the values read.",
    "FindGroupingByAnExpression is written in LINQ, so no SqlQuery file is produced.",
    "The query returns the projection as a non-generic IQueryable with an anonymous element type, following the shape rule for projections.",
    "The MyBatis SQL YEAR(PlacedAt) corresponds to the EF Core translation of PlacedAt.Value.Year on SQL Server.",
    "The CASE expression in the MyBatis SQL corresponds to the C# conditional on CustomerId == 1 with a nullable int. WHERE CustomerId > 0 excludes NULL in both versions, so NULL-year groups behave the same way.",
    "COUNT(*) corresponds to g.Count(), and the result type of both is int.",
    "The {{schema}} placeholder is written in the Schema argument of each [Table] attribute, and nowhere else.",
    "The query class is named FindGroupingByAnExpressionQuery, because a class cannot share the name of the method it holds."
  ]
}
```