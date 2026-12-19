FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    public string Sku { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindGroupingByAnExpression.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindGroupingByAnExpressionQueries
{
    public static IQueryable FindGroupingByAnExpression(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId > 0)
            .GroupBy(o => new
            {
                PlacedYear = o.PlacedAt.Year,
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
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives only the entity classes and one SQL statement (FindGroupingByAnExpression.sql), not the original Dapper C# query. The query was translated from that SQL statement, so the method takes only DbContext ctx, as the caller specifies.",
    "Table names other than ShopOrders are not given in the input. They were assumed to be the class names in plural form: ShopCustomers, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. ShopOrders comes from the SQL statement.",
    "All tables are assumed to be in the schema {{schema}}, written in every [Table] annotation.",
    "Primary keys were not given. ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink are assumed to be keyed by their first Id property (CustomerId, ProductId, DepartmentId, LinkId) via [Key]. ShopOrder is assumed to have the composite key (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId), each via [PrimaryKey].",
    "Column names are assumed to equal the property names, so no [Column] attributes are needed. Column types and identity or computed settings are not known, so no [DatabaseGenerated] or type names are given. The decimal properties use the provider default store type.",
    "Non-nullable string properties carry [Required] (or a non-null initializer where no attribute is needed) and nullable ones (Notes, ParentDepartmentId) are nullable, matching the input's nullability.",
    "No navigation properties or foreign key configuration are added, since the input has none.",
    "The query is written in LINQ, so no SqlQuery file is produced; the input .sql file was used only as the specification of the query.",
    "The GROUP BY key is built as an anonymous type from YEAR(PlacedAt) (translated by EF Core to DATEPART(year, ...)), CompanyId and the CASE expression CustomerId = 1 ? 1 : 0, and the rows are projected to PlacedYear, CompanyId, KeyAccount and OrderCount = COUNT(*).",
    "The method returns the non-generic IQueryable, as the caller allows for a projection. The helper class is named FindGroupingByAnExpressionQueries because a class cannot have the same name as one of its members.",
    "The row order is not compared, so no OrderBy is added."
  ]
}
```