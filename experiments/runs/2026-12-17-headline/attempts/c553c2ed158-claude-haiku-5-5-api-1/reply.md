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
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as Table(\"<name>\", Schema = \"{{schema}}\") with the placeholder left unchanged, as the rules require.",
    "Java Integer key fields are mapped to int; the Java Integer field CustomerId of ShopCustomer is the identity key and is mapped with DatabaseGeneratedOption.Identity, as @GeneratedValue(IDENTITY) states.",
    "Single-column keys that are not generated in Hibernate (ShopProduct, ShopDepartment, ShopProductLink) are marked DatabaseGeneratedOption.None, so EF Core does not assume identity.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation use the class-level [PrimaryKey] attribute of Microsoft.EntityFrameworkCore, with DatabaseGeneratedOption.None on each key member; the Hibernate IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated because they are not entities and would otherwise be registered as entity types.",
    "Nullable Java columns (Notes, ParentDepartmentId, AllocatedQuantity-free Notes of ShopOrderLineAllocation) are mapped to nullable C# types; nullable=false String columns are mapped to non-nullable string with [Required] and the null! initializer; nullable=false primitive columns are mapped to non-nullable value types without [Required].",
    "CustomerId of ShopOrder is kept as a plain scalar column, because the input declares no association between the entities.",
    "LocalDateTime is mapped to DateTime and boolean to bool; no explicit SQL column types are declared, so EF Core's SQL Server defaults apply (datetime2 for DateTime, bit for bool, decimal for decimal with the default precision and scale of the provider).",
    "BigDecimal UnitPrice fields are mapped to decimal without an explicit TypeName; the input states no precision or scale, so none is invented.",
    "The JPQL timestamp literal {ts '2025-01-01 00:00:00'} is translated to new DateTime(2025, 1, 1, 0, 0, 0) with DateTimeKind.Unspecified, which matches the local-time LocalDateTime semantics of the source.",
    "The JPQL query has no projection, so it returns IQueryable<ShopOrder> with whole entities, as the caller's spec requires; no SqlQuery file is needed because the query is written in LINQ.",
    "The query class is named FindConstantOfAMomentQuery, since the query method name FindConstantOfAMoment must stay as the method name and the class name is free.",
    "The entity files use the namespace Shop, as the input's package declaration says.",
    "Only the seven entity classes of the input are translated; no DbContext, configuration or connection string is produced, as the rules require."
  ]
}
```