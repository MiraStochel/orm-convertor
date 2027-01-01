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
    public string Description { get; set; } = string.Empty;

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

FILE: FindResultMapper.query.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultMapper
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx, int extra)
    {
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.ProductId == 1 || ol.ProductId == 2 || ol.ProductId == extra);
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java class maps to the table whose name is the class name in plural form: ShopCustomer to ShopCustomers, ShopOrder to ShopOrders, ShopOrderLine to ShopOrderLines, ShopOrderLineAllocation to ShopOrderLineAllocations, ShopProduct to ShopProducts, ShopDepartment to ShopDepartments, ShopProductLink to ShopProductLinks. The input names no table except in FindResultMapper.xml, which uses ShopOrderLines.",
    "Every entity property has the same name as its column, so no [Column] name attribute is needed.",
    "Java Integer with a NOT NULL column maps to int; Java Integer with a NULL column maps to int?; String with NOT NULL maps to a non-nullable string and with NULL to string?; boolean maps to bool; BigDecimal maps to decimal with TypeName decimal(18,4); LocalDateTime maps to DateTime with TypeName datetime2(3); VARCHAR(32) is declared with TypeName varchar(32).",
    "Nullable-reference-type initializers of string.Empty are used for non-nullable string properties so that the build has no nullability errors; the database values overwrite them when read.",
    "Composite keys are declared with [PrimaryKey] on the class, listing the key properties in the order of the primary key constraint in the schema.",
    "Every key property that is not an identity column carries DatabaseGenerated(None), because Entity Framework Core would otherwise treat a single integer key as generated by the database. ShopCustomers.CustomerId is the only identity column and carries DatabaseGenerated(Identity).",
    "No navigation properties are written and no relationships are mapped. Foreign key columns are plain scalar properties, so the rows read are the same; the FK constraints in the schema are left untouched and are not needed by the queries.",
    "The input declares no Java query in the mapper for ShopCustomer, ShopOrder, ShopOrderLine (apart from findResult), ShopOrderLineAllocation, ShopProduct, ShopDepartment or ShopProductLink. Their resultMap elements are represented only by the entity classes, whose property names match the columns, so no query file is written for them.",
    "FindResult is the only query. Its method name is FindResult, as the caller expects, and its class name is FindResultMapper, the name of the Java interface.",
    "The SQL IN (1, 2, #{extra}) is written as the LINQ disjunction ProductId == 1 || ProductId == 2 || ProductId == extra. ProductId is NOT NULL, so the two forms return the same rows. No SQL file is written because the query is expressed in LINQ.",
    "SELECT * returns every column of ShopOrderLines, which is exactly the set of properties of ShopOrderLine, so the query returns whole entities.",
    "The query is not AsNoTracking, because the environment states that queries track their entities.",
    "The {{schema}} placeholder is written as the schema in each [Table] attribute and is not substituted by the translation itself.",
    "The Java package Shop is the namespace Shop in every file."
  ]
}
```