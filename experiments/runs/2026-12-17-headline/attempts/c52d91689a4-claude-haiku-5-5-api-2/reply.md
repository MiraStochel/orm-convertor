FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Column("Name")]
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    [MaxLength(400)]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("Description")]
    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [Column("Notes")]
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
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Column("ProductName")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Column("Sku", TypeName = "varchar(32)")]
    [Required]
    [MaxLength(32)]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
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
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name")]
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
    [Column("LinkId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindCaseInAProjection.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCaseInAProjectionQuery
{
    public static IQueryable FindCaseInAProjection(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new
            {
                LineNumber = ol.LineNumber,
                Volume = ol.Quantity > 5 ? "bulk" : "single"
            });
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
    "Each Java entity class becomes one C# entity file with the same name, in namespace Shop; the Java package Shop maps to the namespace Shop.",
    "The Java @IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated; composite keys are declared with the [PrimaryKey] attribute of Microsoft.EntityFrameworkCore, in the column order of the Java @Id fields and of the primary key constraints.",
    "No navigation properties are declared: the input has no relationship mappings and the only query reads ShopOrderLine scalars, so the foreign keys are present in the database but not mapped as navigations.",
    "Key columns of tables without IDENTITY (ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks) are marked DatabaseGeneratedOption.None; ShopCustomers.CustomerId is marked Identity, matching the Java GenerationType.IDENTITY.",
    "Java Integer and int map to C# int (int? for the nullable ParentDepartmentId); Java boolean maps to bool; BigDecimal maps to decimal with TypeName decimal(18,4); LocalDateTime maps to DateTime with TypeName datetime2(3); Sku uses TypeName varchar(32) because the database column is VARCHAR, not NVARCHAR.",
    "Nullable columns (Notes, Notes of ShopOrderLineAllocations, ParentDepartmentId) are nullable C# types; NOT NULL string columns are non-nullable C# strings initialised with null! and carry [Required] and [MaxLength] matching the database lengths.",
    "The Java fields lack an explicit length for nvarchar columns in the entity mapping; the lengths are taken from the CREATE TABLE statements in the message.",
    "The JPQL query is translated to LINQ; no SqlQuery file is needed because no FromSqlRaw or SqlQueryRaw is used.",
    "The JPQL case expression becomes a C# conditional expression, which EF Core translates to a SQL CASE expression; the projection is an anonymous type with members LineNumber and Volume.",
    "The query method returns the non-generic IQueryable, as the shape for a projection query names it; the enclosing static class is named FindCaseInAProjectionQuery because a member cannot carry the name of its enclosing class in C#.",
    "The query has no ORDER BY, so no ordering is applied; the caller does not compare row order.",
    "The placeholder {{schema}} is written as the schema in every [Table] attribute, as required.",
    "No connection string, DbContext, or OnModelCreating is provided, as required by the form of the answer."
  ]
}
```