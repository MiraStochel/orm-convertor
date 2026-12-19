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
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [Column("Notes")]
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
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [Column("Name")]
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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindConstantOfAMoment.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindConstantOfAMomentQuery
{
    public static IQueryable<ShopOrder> FindConstantOfAMoment(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.PlacedAt > new DateTime(2025, 1, 1, 0, 0, 0));
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java nested classes CustomerOrderId, OrderLineId and OrderLineAllocationId, which exist only for the Hibernate @IdClass mechanism, are not translated; the composite keys are expressed with the [PrimaryKey] attribute on each entity class, in the field order of the @IdClass.",
    "Composite-key entities (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) carry no [DatabaseGenerated] attribute, since their key columns are assigned, not generated.",
    "ShopCustomer.CustomerId is an IDENTITY column (Hibernate GenerationType.IDENTITY), mapped with DatabaseGeneratedOption.Identity.",
    "The single-column keys of ShopProduct, ShopDepartment and ShopProductLink have no generation strategy in the input, so they are mapped with DatabaseGeneratedOption.None.",
    "Java Integer keys and Integer columns that are not nullable are mapped to int; nullable Integer ParentDepartmentId is mapped to int?; primitive int and boolean are mapped to int and bool.",
    "Java String fields with nullable = false are mapped to non-nullable string with [Required] and initialized with null!; fields without nullable = false are string?.",
    "Java LocalDateTime maps to System.DateTime and BigDecimal maps to decimal. No column types, precisions or lengths are declared, so the existing SQL Server column definitions (for example decimal precision and scale, nvarchar length) are used as they are.",
    "Hibernate's Java field names are kept as public C# property names; the mapping to database column names is given with [Column].",
    "The JPQL query select o from ShopOrder o where o.PlacedAt > {ts '2025-01-01 00:00:00'} is translated to a LINQ query, so no SQL file is needed. The JDBC timestamp literal becomes new DateTime(2025, 1, 1, 0, 0, 0), which EF Core sends as a parameter.",
    "The query class is named FindConstantOfAMomentQuery to avoid a clash with the method name; the method name FindConstantOfAMoment is kept, and it takes only DbContext ctx as the caller specified.",
    "The method returns IQueryable<ShopOrder> from ctx.Set<ShopOrder>() and does not run the query.",
    "Each entity file declares the using directives it needs, and ShopOrder also declares using System for DateTime; the query file relies on the implicit System usings supplied by the caller.",
    "The schema placeholder {{schema}} is written as the schema of every table in the [Table] attributes, as required.",
    "The Java package Shop is mapped to the C# namespace Shop in file-scoped form."
  ]
}
```