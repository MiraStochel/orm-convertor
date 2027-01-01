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

    public string Name { get; set; } = null!;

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

    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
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

    public string ProductName { get; set; } = null!;

    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}

[NotMapped]
public class FindResultRow
{
    public int PlacedYear { get; set; }

    public int CompanyId { get; set; }

    public int KeyAccount { get; set; }

    public int OrderCount { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId > 0)
            .GroupBy(o => new
            {
                PlacedYear = o.PlacedAt.Year,
                o.CompanyId,
                KeyAccount = o.CustomerId == 1 ? 1 : 0
            })
            .Select(g => new FindResultRow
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
  "model": "Claude (Anthropic), model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the plural of the class names (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks); the input gives no table names, and the SQL query's ShopOrders confirms the pattern.",
    "Primary keys are inferred: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId), single keys CustomerId, ProductId, DepartmentId and LinkId. They must match the real tables for EF Core identity resolution, though the read queries do not depend on them.",
    "Column names equal the property names, because Dapper maps by name.",
    "DateTime maps to the EF Core default datetime2; decimal is given TypeName decimal(18,2) to avoid the default-precision warning. Reading the values does not depend on the exact precision.",
    "Non-nullable reference types map to NOT NULL columns and nullable ones to NULL columns, as the input's nullability implies. Non-nullable string properties are initialised with null! to avoid compiler warnings; this does not change mapping.",
    "No navigation properties exist in the input, so no relationships or foreign keys are modelled.",
    "The single-column keys use [Key]; the composite keys use [PrimaryKey]. Key columns are assumed to be read-only for this translation, so no DatabaseGenerated attribute is set.",
    "The projection class FindResultRow is placed in the entity file Shop.cs with [NotMapped], so the caller does not register it as an entity type. Its members are PlacedYear, CompanyId, KeyAccount and OrderCount, all int, matching the int result types of YEAR, COUNT and the CASE expression.",
    "The static class holding the query method is named FindResultQuery, because a member cannot carry the name of its enclosing type in C#.",
    "The query is written in LINQ, so no SqlQuery file is produced. DateTime.Year translates to DATEPART(year, ...), which is equivalent to YEAR in SQL Server; the conditional translates to CASE WHEN ... THEN 1 ELSE 0 END.",
    "The whole translation is not run or checked against a database; equivalence of the GROUP BY result is by reasoning only."
  ]
}
```