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
    public string ProductName { get; set; } = string.Empty;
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

FILE: FindListAggregationOverACorrelatedSubquery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindListAggregationOverACorrelatedSubqueryQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Descriptions { get; set; }
    }

    public static IQueryable<Row> FindListAggregationOverACorrelatedSubquery(DbContext ctx)
    {
        IQueryable<ShopOrderLine> orderLines = ctx.Set<ShopOrderLine>();

        return ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 20)
            .Select(p => new Row
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Descriptions = string.Join("; ",
                    orderLines
                        .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 2)
                        .OrderBy(ol => ol.LineNumber)
                        .Select(ol => ol.Description))
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to the model itself",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives table names only for ShopOrderLines and ShopProducts (from the SQL). The other entities map to the pluralized class names: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks.",
    "Column names equal the property names of the entity classes.",
    "Composite keys are assumed: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Single keys are assumed for ShopCustomer (CustomerId), ShopProduct (ProductId), ShopDepartment (DepartmentId) and ShopProductLink (LinkId).",
    "No DatabaseGenerated attributes are set, since the translated code only reads; no navigations or relationships are defined.",
    "Decimal properties use the EF Core default SQL Server mapping, with no explicit precision or scale.",
    "Non-nullable string properties get an empty-string initializer to avoid nullable warnings; nullable ones follow the input (Notes, Descriptions).",
    "The source SQL is translated to LINQ, so no SqlQuery file is needed. Ordering uses OrderBy(LineNumber) and string.Join(\"; \", ...) is assumed to translate to STRING_AGG ... WITHIN GROUP (ORDER BY LineNumber) on SQL Server, with NULL when no line matches, as in the source SQL.",
    "The correlated subquery correlates only on ProductId, as in the source SQL (not on CompanyId or OrderId).",
    "The projection element type is a public nested class Row inside the static query class, so the caller gets a typed result with the members ProductId, ProductName and Descriptions.",
    "The projection's string members follow the source nullability: ProductName is non-nullable, Descriptions is nullable.",
    "All entity classes of the input are kept in one file, Shop.cs, as in the input.",
    "The schema placeholder {{schema}} is written in every Table attribute."
  ]
}
```