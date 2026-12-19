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
  "model": "Claude (Anthropic large language model); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema of every table in the Table attributes; no SQL text was needed because the only query is written in LINQ.",
    "Entity classes use the namespace Shop, as the Java package Shop is the only namespace of the input.",
    "Java field names are kept as C# property names (CustomerId, Name, Notes, etc.), and columns map by convention to properties of the same name.",
    "Java Integer and int map to C# int; the nullable Java-side columns (Notes, ParentDepartmentId) map to string? and int?; NOT NULL columns map to non-nullable reference or value types.",
    "Java BigDecimal maps to decimal with the database type decimal(18,4) stated explicitly; LocalDateTime maps to DateTime with datetime2(3) stated explicitly; the VARCHAR(32) column Sku maps to varchar(32) explicitly.",
    "Single-column primary keys that are not identity columns (ShopProducts, ShopDepartments, ShopProductLinks) and all composite-key columns carry DatabaseGenerated(None), so EF Core does not generate values for them. ShopCustomers.CustomerId is an identity column and carries DatabaseGenerated(Identity).",
    "Composite keys are declared with the class-level PrimaryKey attribute of Microsoft.EntityFrameworkCore, in the order of the Java @IdClass key fields.",
    "The Java @IdClass inner classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: EF Core needs no key class, and they would only add public nested types.",
    "The foreign keys are not mapped as navigation properties, since the Java entities have no relationship fields; the scalar foreign key columns are mapped as they are.",
    "The Java entities carry no @Table on the ShopProduct, ShopDepartment, and ShopProductLink classes beyond the schema and name given; the names and schema from the input are used as given.",
    "The projection query returns a non-generic IQueryable whose elements are anonymous objects with members LineNumber and Volume; the caller reads them by name. The class FindCaseInAProjectionQuery is the one public static class of the query file.",
    "The JPQL CASE expression is translated as a C# conditional (Quantity > 5 ? \"bulk\" : \"single\"), which EF Core translates to a SQL CASE WHEN expression.",
    "The rows of the result are not ordered, since the order of rows is not compared.",
    "No SqlQuery file is written, because no query is written as raw SQL through EF Core.",
    "The entity classes are not marked Owned, ComplexType, or NotMapped, so the caller registers all seven of them as entity types.",
    "The Java class and file names are kept, so the file names are ShopCustomer.cs, ShopOrder.cs, ShopOrderLine.cs, ShopOrderLineAllocation.cs, ShopProduct.cs, ShopDepartment.cs, ShopProductLink.cs and FindCaseInAProjection.cs."
  ]
}
```