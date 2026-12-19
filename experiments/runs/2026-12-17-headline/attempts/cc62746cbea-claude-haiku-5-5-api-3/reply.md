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
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
            .ThenBy(ol => ol.CompanyId)
            .ThenBy(ol => ol.OrderId)
            .AsNoTracking()
            .Skip(skip)
            .Take(take);
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the model itself)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input names only the table ShopOrderLines (in the SQL file). The other six tables are assumed to be the plural of their class names: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks, all in schema {{schema}}.",
    "Primary keys were inferred from the input: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); single-column keys for ShopCustomer (CustomerId), ShopProduct (ProductId), ShopDepartment (DepartmentId) and ShopProductLink (LinkId).",
    "Column names are assumed to equal the property names, so no [Column] attributes were added. No lengths, precisions, identity options or nullability overrides were added, since the translated code only reads rows.",
    "Composite keys use the class-level [PrimaryKey] attribute with string property names, because nameof cannot refer to instance members in a class-level attribute.",
    "The input SQL file FindPaginationWithBoundCounts.sql was translated into the LINQ query file FindPaginationWithBoundCounts.cs. No SqlQuery file was written, because the query is not written as SQL through EF Core.",
    "The query class is named FindPaginationWithBoundCountsQuery, because a member cannot have the same name as its enclosing type. The method name FindPaginationWithBoundCounts and its parameters skip and take are kept.",
    "The source orders only by LineNumber ascending. ThenBy(CompanyId) and ThenBy(OrderId) were added so that rows with equal LineNumber have a deterministic order; the primary ordering is unchanged. If LineNumber is unique in the data, the added ordering has no effect.",
    "AsNoTracking() was added to match the read-only Dapper query.",
    "Skip and Take are translated by EF Core into OFFSET ... ROWS FETCH NEXT ... ROWS ONLY on SQL Server 2022, which matches the source SQL.",
    "Non-nullable string properties were kept as in the input. With nullable reference types enabled, the compiler may report CS8618 warnings for them, but these are not errors.",
    "The decimal UnitPrice properties were kept without a column type, so their SQL type is whatever the database defines; reading values is unaffected."
  ]
}
```