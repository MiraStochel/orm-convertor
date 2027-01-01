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
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
[Table("ShopOrders", Schema = "{{schema}}")]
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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Table("ShopOrderLines", Schema = "{{schema}}")]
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
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = string.Empty;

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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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

    [MaxLength(400)]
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
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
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
    public static IQueryable<ShopDepartment> FindResult(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        return departments.Where(d => departments.Any(c =>
            c.ParentDepartmentId == d.DepartmentId
            && d.ParentDepartmentId < c.DepartmentId));
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The MyBatis query findResult is a correlated '< SOME' subquery. It is translated as LINQ, which is equivalent: a department d qualifies when some child c (c.ParentDepartmentId = d.DepartmentId) has d.ParentDepartmentId < c.DepartmentId. A NULL ParentDepartmentId makes the comparison unknown and the row is excluded, as in the source. An empty child set gives no rows, as with SOME over an empty subquery. No SqlQuery file was needed because the query is written in LINQ.",
    "The query class is named FindResultQueries because a member cannot have the same name as its enclosing class (CS0542); the method keeps the name FindResult.",
    "The inner set is held in a local IQueryable built from ctx.Set<ShopDepartment>() and referenced inside Any, so the correlated subquery is translated into SQL against the same table.",
    "The query returns whole ShopDepartment entities with the columns DepartmentId, ParentDepartmentId and Name, as the MyBatis resultType ShopDepartment does. No ordering is applied, since the caller does not compare order.",
    "The Java classes map to C# classes of the same name in namespace Shop, with property names kept as in the input. Java Integer maps to int for non-null columns and int? for nullable columns (ParentDepartmentId, Notes). Java int and boolean map to int and bool. Java BigDecimal maps to decimal, LocalDateTime to DateTime, and String to string (string? for nullable columns).",
    "Each table is mapped to its own entity with [Table(..., Schema = \"{{schema}}\")]. Single-column primary keys use [Key]. Composite primary keys use the class-level [PrimaryKey] attribute in the order of the SQL constraint. Primary keys without identity are marked DatabaseGeneratedOption.None; ShopCustomers.CustomerId is marked Identity.",
    "Column types are given with TypeName where the SQL type is not the EF Core default: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, varchar(32) for Sku. String lengths are given with MaxLength, and NOT NULL string columns with Required.",
    "The entities are scalar-only. No navigation properties and no foreign-key configuration are declared, since the query needs none. The foreign keys of the database are not mapped, and no other table is read.",
    "The ShopMapper.xml resultMaps (customer, customerOrder, orderLine, orderLineAllocation, product, department, productLink) contain no query. Their id and result mappings are covered by the entity classes and their key attributes, so no query file is produced for them.",
    "Entity classes are public, have the implicit parameterless constructor and contain no DbContext, configuration or fluent mapping. Non-null string properties are initialized to string.Empty to avoid nullable warnings; EF Core overwrites them when it materializes rows.",
    "The date and time value of PlacedAt is read as an unspecified DateTime, as the UTC process and the mapping specify; no conversion is applied.",
    "The Schema value in every Table attribute is the placeholder {{schema}}, as the task requires, and no SQL text is written."
  ]
}
```