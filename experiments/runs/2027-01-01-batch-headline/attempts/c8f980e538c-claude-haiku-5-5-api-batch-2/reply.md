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
    public string Name { get; set; } = null!;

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
    public string Description { get; set; } = null!;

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
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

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
    public string Name { get; set; } = null!;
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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        IQueryable<ShopOrderLineAllocation> allocations = ctx.Set<ShopOrderLineAllocation>();
        IQueryable<ShopOrder> orders = ctx.Set<ShopOrder>();

        return ctx.Set<ShopOrderLine>().Where(ol =>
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
  "model": "Claude (Anthropic); the exact model version is not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query in the input is findResult in FindResultMapper.xml; the resultMap entries in ShopMapper.xml are result mappings, not queries, so they produce no query file.",
    "findResult is translated to LINQ, so no SqlQuery file is needed. The EXISTS with an inner join is expressed as nested Any calls; an inner join on the primary key of ShopOrders cannot change the result of an EXISTS.",
    "The FindResult query class is named FindResultQuery, because a class named FindResult cannot hold a method named FindResult. The file is named FindResultQuery.cs.",
    "The input SQL's SELECT * returns the seven ShopOrderLines columns, which match the ShopOrderLine entity, so the query returns whole ShopOrderLine entities.",
    "The {{schema}} placeholder is written as the schema of every Table attribute, as the rules require.",
    "Java Integer and boolean types are mapped to int and bool, because every such column is NOT NULL in the database. Only Notes (ShopCustomers and ShopOrderLineAllocations) and ParentDepartmentId are nullable, and they map to string? and int?.",
    "The composite keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations are declared with the PrimaryKey attribute, in the column order of the database primary keys.",
    "Single-column keys of ShopProducts, ShopDepartments and ShopProductLinks have no IDENTITY in the database, so they are marked DatabaseGeneratedOption.None. Without this, EF Core would treat an int key as generated on add. ShopCustomers.CustomerId is an IDENTITY column and is marked Identity.",
    "Composite key components are marked DatabaseGeneratedOption.None, which matches the database, where they have no IDENTITY.",
    "Decimal columns use TypeName decimal(18,4), datetime2 uses datetime2(3), and the VARCHAR column Sku uses varchar(32), so the mapping matches the declared column types. This affects only the model, not how the values are read.",
    "Foreign keys are in the database but not mapped as navigation properties. The FindResult query does not use navigations, and leaving them out avoids ambiguous relationship discovery for the self-reference of ShopDepartments and the two references of ShopProductLinks. Foreign key columns are mapped as plain scalar properties.",
    "String properties that are non-nullable in the database are initialized with null! to satisfy nullable reference types without changing the database mapping.",
    "The Java class names and property names are kept. The Java package Shop is the namespace Shop.",
    "Row order is not compared, as the caller specifies, so the query has no OrderBy."
  ]
}
```