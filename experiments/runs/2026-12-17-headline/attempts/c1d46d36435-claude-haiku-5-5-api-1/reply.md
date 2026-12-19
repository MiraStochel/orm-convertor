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

FILE: FindLikeWithAnEscapedWildcard.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLikeWithAnEscapedWildcardQuery
{
    public static IQueryable<ShopProduct> FindLikeWithAnEscapedWildcard(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, "W!_%", "!"));
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The database tables are named after the input classes with a plural form: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. The SQL file confirms ShopProducts.",
    "Every table lives in the schema {{schema}}, written as Schema = \"{{schema}}\" in each [Table] attribute.",
    "Single-column keys are the first identifier property of each class: CustomerId, ProductId, DepartmentId, LinkId. They carry [Key].",
    "Composite keys are assumed from the leading identifier columns: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). They are declared with [PrimaryKey] of Microsoft.EntityFrameworkCore.",
    "No navigation properties or foreign keys are mapped, because the input declares none. ShopDepartment.ParentDepartmentId is a plain nullable int.",
    "Column types, lengths and nullability are not given in the input. No [MaxLength], [Column(TypeName)] or [Required] attributes are added. Decimal columns use EF Core's default decimal mapping; reading them should not change values for the given data.",
    "Identity generation is left to EF Core's convention for integer keys. This does not affect the read queries.",
    "DateTime maps to the SQL Server datetime2 default and bool to bit. Both are read without conversion.",
    "The non-nullable string properties are kept as in the input, without initializers, so the compiler may emit CS8618 warnings. These are not errors.",
    "The SQL query is translated to LINQ with EF.Functions.Like(p.ProductName, \"W!_%\", \"!\"), which SQL Server renders as LIKE ... ESCAPE '!'. The SQL is therefore not kept as a FromSqlRaw statement, and no SqlQuery file is written.",
    "The query wrapper class is named FindLikeWithAnEscapedWildcardQuery, because a static class cannot share the name of its method. The method name FindLikeWithAnEscapedWildcard is kept.",
    "The method returns the whole ShopProduct entity via ctx.Set<ShopProduct>(), without AsNoTracking, which does not change the rows returned.",
    "Only the public classes in Shop.cs are entity types. None of them is marked [Owned], [ComplexType] or [NotMapped]. The single entity file Shop.cs holds all entity classes, and its file name matches the input."
  ]
}
```