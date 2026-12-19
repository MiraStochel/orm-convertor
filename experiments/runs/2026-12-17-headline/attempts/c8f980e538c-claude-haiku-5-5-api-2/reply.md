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

FILE: FindCorrelatedExistsWithAJoin.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCorrelatedExistsWithAJoinMapper
{
    public static IQueryable<ShopOrderLine> FindCorrelatedExistsWithAJoin(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();
        IQueryable<ShopOrderLineAllocation> allocations = ctx.Set<ShopOrderLineAllocation>();
        IQueryable<ShopOrder> orders = ctx.Set<ShopOrder>();

        return lines.Where(ol => allocations.Any(a =>
            a.CompanyId == ol.CompanyId
            && a.OrderId == ol.OrderId
            && a.LineNumber == ol.LineNumber
            && orders.Any(o =>
                o.CompanyId == a.CompanyId
                && o.OrderId == a.OrderId
                && o.CustomerId > 1)));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not verified by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindCorrelatedExistsWithAJoin is the only query in the input; it is written in LINQ, so no SqlQuery file is produced. ShopMapper.xml contains only resultMaps, which are replaced by the entity mappings and produce no query files.",
    "Each Java class maps to the table of the same root name with the suffix in the SQL (ShopCustomer to ShopCustomers, ShopOrder to ShopOrders, ShopOrderLine to ShopOrderLines, ShopOrderLineAllocation to ShopOrderLineAllocations, ShopProduct to ShopProducts, ShopDepartment to ShopDepartments, ShopProductLink to ShopProductLinks), in the schema {{schema}}, which is written literally in every Table attribute.",
    "Java property names are kept as C# property names; they already match the column names, so no Column name attributes are needed.",
    "Java Integer and int map to C# int; a nullable column (ShopDepartments.ParentDepartmentId, ShopOrderLineAllocations.Notes, ShopCustomers.Notes) maps to int? or string?. Java Integer fields that map to NOT NULL columns are non-nullable in C#.",
    "Java boolean maps to C# bool (SQL BIT); LocalDateTime maps to DateTime with Column TypeName datetime2(3); BigDecimal maps to decimal with TypeName decimal(18,4); Sku maps to varchar(32) by TypeName, other strings to nvarchar with MaxLength.",
    "Non-nullable string properties are initialized to string.Empty to satisfy nullable reference types; [Required] is set for NOT NULL string columns.",
    "ShopCustomers.CustomerId is IDENTITY and is marked DatabaseGenerated Identity. All other keys are marked DatabaseGenerated None, because the database defines them without IDENTITY.",
    "Composite keys use the class-level [PrimaryKey] attribute of Microsoft.EntityFrameworkCore with the key property names in the order of the primary key constraint.",
    "No navigation properties and no foreign-key configuration are generated; the foreign keys in the database do not affect the query results. The self-referencing ShopDepartments foreign key is therefore not mapped.",
    "The LINQ query uses the same semantics as the SQL: the EXISTS subquery joins ShopOrderLineAllocations with ShopOrders on CompanyId and OrderId, filters on the three key columns of the outer line, and requires CustomerId greater than 1. The local IQueryable variables are captured sets from ctx.Set<T>() and are translated as query roots.",
    "The query class is named FindCorrelatedExistsWithAJoinMapper, following the mapper namespace of the input; the method is named FindCorrelatedExistsWithAJoin as in the input and takes only DbContext ctx, as the caller requires.",
    "The SQL statement's SELECT * returns the seven columns of ShopOrderLines, which match the properties of ShopOrderLine, so the whole-entity result carries the fields the caller reads.",
    "The entity classes are public and in the namespace Shop; the caller registers only the seven entity classes, and the query class is not an entity type."
  ]
}
```