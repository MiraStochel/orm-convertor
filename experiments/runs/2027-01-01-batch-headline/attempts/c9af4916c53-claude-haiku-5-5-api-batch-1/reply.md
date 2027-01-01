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
    public string Name { get; set; } = string.Empty;

    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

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

    [NotMapped]
    public sealed record CustomerOrderId(int CompanyId, int OrderId);
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
    public string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public sealed record OrderLineId(int CompanyId, int OrderId, int LineNumber);
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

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

    [NotMapped]
    public sealed record OrderLineAllocationId(int CompanyId, int OrderId, int LineNumber, int AllocationId);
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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = string.Empty;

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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQueries
{
    public static IQueryable<ShopProduct> FindResult(DbContext ctx, string prefix)
    {
        string pattern = (prefix ?? string.Empty) + "%";
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude, an AI model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the Schema of every Table attribute, as required.",
    "Entity classes are public with get/set properties; non-nullable Java fields become non-nullable C# types, nullable Java fields become nullable C# types.",
    "Identity generation is declared only for ShopCustomer.CustomerId (GenerationType.IDENTITY); all other keys are declared DatabaseGeneratedOption.None, matching the Hibernate mapping that has no generation strategy.",
    "Composite keys are declared with the PrimaryKey attribute at class level, listing the key properties in the order of the Java @Id fields; no Key attribute is used on them.",
    "The Java IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as nested positional records marked NotMapped, so they are excluded from entity registration and do not affect the model.",
    "No MaxLength, TypeName or precision is given for string or decimal columns because the input states none; the column types already exist in the database. Decimal properties use the EF Core default decimal mapping, which can log a precision warning at model build but does not change the values read.",
    "The Java field 'boolean' maps to C# bool and LocalDateTime maps to DateTime (datetime2 by default), as no other column type is specified.",
    "The JPQL query 'select p from ShopProduct p where p.ProductName like concat(:prefix, '%')' is translated to LINQ with EF.Functions.Like against a pattern computed as (prefix ?? empty) + '%'. The pattern is computed outside the query so that it is sent as one parameter. The LIKE wildcards in the prefix are not escaped, as in the source. The null-prefix handling follows concat semantics (null treated as empty); the source's exact null behavior in Hibernate's SQL Server dialect was not verified, so a null prefix is an open point.",
    "The query returns whole ShopProduct entities with default change tracking, as stated in the environment; no projection, no SqlQuery file, because no SQL text is used.",
    "The query class is named FindResultQueries, because a class cannot have a member with the same name as itself and the method must be named FindResult.",
    "The composite-key entities rely on the natural key columns being non-null; no conversion or value generator is added.",
    "No DbContext, configuration, connection string or other package is included, as required."
  ]
}
```