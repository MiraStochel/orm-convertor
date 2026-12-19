FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
}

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

    [MaxLength(200)]
    public string Description { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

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

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [MaxLength(100)]
    public string ProductName { get; set; }

    [Column(TypeName = "varchar(32)")]
    [MaxLength(32)]
    public string Sku { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }
}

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

FILE: FindLikeWithAnEscapedWildcard.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLikeWithAnEscapedWildcardQuery
{
    public static IQueryable<ShopProduct> FindLikeWithAnEscapedWildcard(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, "W!_%", "!"));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not available to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes are kept in one file, Shop.cs, in the file-scoped namespace Shop, with the input's class and property names and types.",
    "Every table name in [Table] is written with Schema = \"{{schema}}\", as the rules require.",
    "ShopCustomer.CustomerId is an IDENTITY column and is marked DatabaseGeneratedOption.Identity. The other single-column keys (ProductId, DepartmentId, LinkId) have no IDENTITY in the DDL and are marked DatabaseGeneratedOption.None.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation use [PrimaryKey] with the key properties in the order of the DDL primary key. Each of their key properties is marked DatabaseGeneratedOption.None.",
    "Column types are set explicitly where the EF Core default differs from the DDL: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, and varchar(32) for Sku. String lengths are set with [MaxLength] to match the NVARCHAR and VARCHAR sizes.",
    "Nullability follows the DDL and the input's reference-type annotations: Name, Notes, Description, Sku, ProductName and Notes of the allocation are mapped as in the DDL, and nullable reference types make the optional columns NULL.",
    "No navigation properties, no relationship configuration and no DbContext are added; the foreign keys already exist in the database and the translated queries do not need them.",
    "The non-nullable string properties without an initializer keep the input's declarations, so the compiler reports CS8618 warnings; these are warnings, not errors.",
    "The source SQL query FindLikeWithAnEscapedWildcard is translated to LINQ with EF.Functions.Like(p.ProductName, \"W!_%\", \"!\"), which produces the same LIKE ... ESCAPE predicate. Therefore no SqlQuery file is written.",
    "The query class is named FindLikeWithAnEscapedWildcardQuery, because C# forbids a member having the same name as its enclosing type, and the method keeps the name FindLikeWithAnEscapedWildcard.",
    "The method returns IQueryable<ShopProduct> built from ctx.Set<ShopProduct>() and does not execute the query. Because the source is SELECT *, every column is read into the entity properties.",
    "The caller registers ShopProduct and the other public entity classes in the context, and the query class is not an entity type."
  ]
}
```