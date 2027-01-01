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
    [Column(TypeName = "decimal(18, 2)")]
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
    [Column(TypeName = "decimal(18, 2)")]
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        // One row per ProductId: the row that ROW_NUMBER() would number 1, i.e. the row
        // for which no other row of the same product ranks before it by
        // Quantity DESC, LineNumber ASC, then CompanyId and OrderId ASC (the last two
        // only break ties that the source leaves undefined; the key makes the order total).
        return lines
            .Where(ol => !lines.Any(o =>
                o.ProductId == ol.ProductId
                && (o.Quantity > ol.Quantity
                    || (o.Quantity == ol.Quantity
                        && (o.LineNumber < ol.LineNumber
                            || (o.LineNumber == ol.LineNumber
                                && (o.CompanyId < ol.CompanyId
                                    || (o.CompanyId == ol.CompanyId && o.OrderId < ol.OrderId))))))))
            .Select(ol => new { ol.ProductId, ol.LineNumber, ol.Quantity });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table of ShopOrderLine is ShopOrderLines, as the SQL text names it. The other tables are assumed to be ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks, the plural of the class name.",
    "Every table is in the schema {{schema}}, written as a placeholder in each [Table] annotation.",
    "Column names equal property names; no other column attributes are assumed.",
    "Composite keys are assumed from the shared identifiers: (CompanyId, OrderId) for ShopOrder, (CompanyId, OrderId, LineNumber) for ShopOrderLine, and (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation. Single keys are the first Id property of ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink. The key does not change the rows that FindResult returns.",
    "Non-nullable reference properties are mapped as required columns and nullable ones as optional, following the C# annotations of the input. The input's non-nullable string properties are kept as they are, so the compiler may report CS8618 warnings.",
    "UnitPrice columns are given the store type decimal(18, 2) to avoid the default-precision warning. This is a guess. It does not affect what the query reads, because FindResult does not read UnitPrice.",
    "DateTime maps to the EF Core default store type, and no explicit store type is given.",
    "FindResult is written in LINQ, not as SQL, so no SqlQuery file is supplied. It reproduces the ROW_NUMBER() filter with a NOT EXISTS subquery over the same ordering.",
    "The source orders ties on (Quantity, LineNumber) arbitrarily. The translation breaks such ties by CompanyId and then OrderId, so it returns exactly one row per ProductId. This is one of the results the source SQL can return.",
    "The return type is the non-generic IQueryable, because the projection is an anonymous type. No extra entity class is created for the result.",
    "The order of the result rows is not specified, since the caller does not compare it.",
    "The input's Shop namespace is kept for all files. All entity classes are in one file, Shop.cs, with the usings of all the attributes it uses."
  ]
}
```