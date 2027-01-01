FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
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

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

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

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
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

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultMapper
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();
        IQueryable<ShopOrderLineAllocation> allocations = ctx.Set<ShopOrderLineAllocation>();
        IQueryable<ShopOrder> orders = ctx.Set<ShopOrder>();

        return lines.Where(ol =>
            allocations.Any(a =>
                a.CompanyId == ol.CompanyId &&
                a.OrderId == ol.OrderId &&
                a.LineNumber == ol.LineNumber &&
                orders.Any(o =>
                    o.CompanyId == a.CompanyId &&
                    o.OrderId == a.OrderId &&
                    o.CustomerId > 1)));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not reported by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no select statements, so no query files were produced for it; its resultMaps are reflected by the entity classes.",
    "FindResultMapper.xml contains one select, findResult, translated to one LINQ query (FindResult.cs) rather than to FromSqlRaw, so no SqlQuery file was produced.",
    "The EXISTS with INNER JOIN of the source is translated as nested Any subqueries; all compared columns are NOT NULL, so the translation returns the same rows.",
    "The literal 1 of the source condition o.CustomerId > 1 is kept as a constant in the query.",
    "Entity classes have scalar properties only and no navigation properties, because the input declares none; the foreign keys of the tables are not mapped as relationships.",
    "Java int and boolean map to C# int and bool (non-nullable); Integer key and nullable columns map to int? or string?, and the Java String fields with NOT NULL columns map to non-nullable string.",
    "Single-column primary keys without IDENTITY in the table definitions (ShopProducts, ShopDepartments, ShopProductLinks) and all composite primary keys are marked DatabaseGenerated None; ShopCustomers.CustomerId is marked Identity.",
    "Composite keys use the class-level [PrimaryKey] attribute of Microsoft.EntityFrameworkCore with the property names in key order.",
    "Sku is mapped to varchar(32) and the DECIMAL(18,4) columns to decimal(18,4) and DATETIME2(3) to datetime2(3) with explicit TypeName, since no value converter or provider configuration is allowed.",
    "The query class is named FindResultMapper (matching the source mapper name) and the file is named FindResult.cs; the method name FindResult and its single DbContext parameter follow the source query.",
    "String properties are initialized to string.Empty to satisfy nullable reference types; the mapped column lengths are given by MaxLength and the NOT NULL state by the non-nullable type and Required.",
    "The schema placeholder {{schema}} is written in the Table attributes as required, and no other schema is referenced."
  ]
}
```