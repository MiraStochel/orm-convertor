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
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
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

FILE: FindPaginationWithBoundCounts.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPaginationWithBoundCountsQuery
{
    public static IQueryable<ShopOrderLine> FindPaginationWithBoundCounts(DbContext ctx, int skip, int take)
    {
        return ctx.Set<ShopOrderLine>()
            .OrderBy(ol => ol.LineNumber)
            .Skip(skip)
            .Take(take);
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table names are the class names in the plural: ShopCustomers, ShopOrders, ShopProducts, ShopDepartments, ShopProductLinks, ShopOrderLineAllocations. ShopOrderLines is taken from the SQL text.",
    "Column names equal the property names; no column renaming exists in the input.",
    "The input gives no key information. Single-column keys are assumed for ShopCustomer (CustomerId), ShopProduct (ProductId), ShopDepartment (DepartmentId) and ShopProductLink (LinkId). Composite keys are assumed for ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). EF Core needs a key to map each entity.",
    "Column nullability follows the nullable annotations of the input properties: non-nullable reference types are NOT NULL, nullable ones are NULL. Reads are not affected by the database's actual nullability.",
    "No column type, length or precision is declared (for example decimal precision of UnitPrice), so the EF Core defaults apply. These defaults affect only writes and parameter typing, not the rows read.",
    "No DatabaseGenerated attribute is set. This does not affect the read-only queries.",
    "The SQL query FindPaginationWithBoundCounts is written in LINQ (OrderBy LineNumber, Skip, Take) instead of FromSqlRaw, so no SqlQuery file is produced. EF Core translates Skip/Take into OFFSET ... ROWS FETCH NEXT ... ROWS ONLY with parameters, and the ordering is the same as the source's ORDER BY ol.LineNumber ASC.",
    "The source ORDER BY LineNumber does not break ties. The LINQ version does not break them either, so the relative order of rows that share a LineNumber is decided by SQL Server and may differ from the source's order.",
    "The entity classes keep the input's non-nullable string properties without initializers, so the build emits CS8618 warnings. These are warnings only.",
    "The entity classes are in the namespace Shop, as in the input. The query class is FindPaginationWithBoundCountsQuery in the same namespace.",
    "The schema placeholder {{schema}} is written in every Table attribute and is replaced before compilation."
  ]
}
```