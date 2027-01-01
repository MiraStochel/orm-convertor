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
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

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
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopDepartment> FindResult(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        return departments.Where(d => d.ParentDepartmentId != null
            && departments.Any(c => c.ParentDepartmentId == d.DepartmentId
                                 && d.ParentDepartmentId < c.DepartmentId));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reported by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The FindResult query is written in LINQ, so no SqlQuery file is added. The source SQL 'd.ParentDepartmentId < SOME (subquery)' is rewritten as an EXISTS over the children c of d (c.ParentDepartmentId = d.DepartmentId) with d.ParentDepartmentId < c.DepartmentId. SOME over an empty set and over NULL comparisons yields no row, and so does the rewrite, so the returned rows are the same.",
    "The d.ParentDepartmentId != null test is redundant with the NULL semantics of the comparison but is kept to make the intent explicit.",
    "The source SELECT * returns the columns DepartmentId, ParentDepartmentId and Name, which are exactly the properties of ShopDepartment, so the query returns whole ShopDepartment entities.",
    "The query file is named FindResult.cs and its static class is FindResultQuery; the method is named FindResult, as in the source, and takes only DbContext ctx.",
    "Entity classes are named after the Java classes and keep their property names. Namespace is Shop, file-scoped, as the input's package is Shop.",
    "Table names are the ShopXxx names of the database, and each [Table] annotation carries Schema = \"{{schema}}\".",
    "CustomerId of ShopCustomer is an IDENTITY column and is mapped with DatabaseGenerated Identity. The other primary keys are not identity columns and are mapped with DatabaseGenerated None, so EF Core does not generate their values.",
    "Composite primary keys are declared with the [PrimaryKey] attribute of Microsoft.EntityFrameworkCore, with the key properties in the order of the database primary key.",
    "Column types are made explicit: NVARCHAR(n) by MaxLength(n) on string properties; VARCHAR(32) for Sku by Column TypeName \"varchar(32)\"; DECIMAL(18,4) by TypeName \"decimal(18,4)\"; DATETIME2(3) by TypeName \"datetime2(3)\".",
    "Non-nullable reference properties are declared with a null-forgiving initializer and marked Required where the column is NOT NULL; nullable columns (Notes, ParentDepartmentId) are declared as nullable types.",
    "Foreign keys are mapped only as scalar properties. No navigation properties are added, because the task asks for attributes only and the queries do not use navigations.",
    "Unmapped Java fields and the MyBatis resultMap and resultType elements are translated only as entity mapping, since the queries are translated individually; the resultMap id names are not used as C# names.",
    "Boolean fields map to bool and BIT columns; Java int and Integer map to int (and int? for the nullable ParentDepartmentId); BigDecimal maps to decimal; LocalDateTime maps to DateTime.",
    "No DbContext, configuration or connection string is written, as the task requires."
  ]
}
```