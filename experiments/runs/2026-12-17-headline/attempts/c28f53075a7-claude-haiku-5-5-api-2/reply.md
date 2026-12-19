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
    public class FindGroupingByAnExpressionRow
    {
        public int PlacedYear { get; set; }

        public int CompanyId { get; set; }

        public int KeyAccount { get; set; }

        public int OrderCount { get; set; }
    }

    public static IQueryable<FindGroupingByAnExpressionRow> FindGroupingByAnExpression(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId > 0)
            .GroupBy(o => new
            {
                PlacedYear = o.PlacedAt.Year,
                o.CompanyId,
                KeyAccount = o.CustomerId == 1 ? 1 : 0
            })
            .Select(g => new FindGroupingByAnExpressionRow
            {
                PlacedYear = g.Key.PlacedYear,
                CompanyId = g.Key.CompanyId,
                KeyAccount = g.Key.KeyAccount,
                OrderCount = g.Count()
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The SQL statement reads table {{schema}}.ShopOrders, so entity ShopOrder maps to table ShopOrders.",
    "The other table names (ShopCustomers, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks) are guessed by pluralizing the class names in the same way as ShopOrders. They are not used by the query.",
    "Primary keys are not stated in the input. ShopOrder uses (CompanyId, OrderId), ShopOrderLine uses (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation uses (CompanyId, OrderId, LineNumber, AllocationId), all as composite keys via [PrimaryKey]. The other entities use their first Id property as [Key].",
    "Column names equal property names, and column types use EF Core defaults (decimal as decimal(18,2), strings as nvarchar(max), DateTime as datetime2). No DatabaseGenerated attribute is set, so the EF Core key conventions apply.",
    "Non-nullable string properties are marked [Required] and initialized to string.Empty to avoid nullable warnings. Nullable strings and int? are left optional.",
    "The SQL statement is translated to LINQ: Where, then GroupBy on the same three expressions (DateTime.Year, CompanyId, and a conditional returning 1 or 0), then Select with Count. EF Core translates DateTime.Year to DATEPART(year, ...), which is the same result as YEAR(). No SqlQuery file is needed because no SQL text is passed to EF Core.",
    "The projection type FindGroupingByAnExpressionRow is a public class nested in the static query class, so the query can return IQueryable<T> with named members. It is not an entity type.",
    "The query has no parameters, so the method takes only DbContext ctx.",
    "The entity file is named Shop.cs and the query file FindGroupingByAnExpression.cs. The static class name FindGroupingByAnExpressionQueries differs from the method name, because C# forbids a member with the same name as its enclosing type."
  ]
}
```