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

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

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

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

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
        return ctx.Set<ShopDepartment>().Where(d =>
            !ctx.Set<ShopDepartment>().Any(c =>
                c.DepartmentId > d.DepartmentId
                && (c.ParentDepartmentId == null || d.DepartmentId >= c.ParentDepartmentId)));
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes of Shop.cs are kept in one entity file Shop.cs in namespace Shop; the NHibernate mapping Shop.hbm.xml has no output role and is translated into attributes only.",
    "The {{schema}} placeholder is used as the schema in every [Table] annotation.",
    "The virtual modifiers of the input are dropped, since no lazy-loading proxies are used; non-nullable reference properties are initialised with null! under nullable reference types.",
    "ShopCustomers.CustomerId is an identity column and is marked DatabaseGenerated Identity; ShopProducts, ShopDepartments and ShopProductLinks use assigned keys and are marked DatabaseGenerated None, so that EF Core does not treat their integer keys as identity.",
    "Composite keys are declared with [PrimaryKey] and every key property is marked DatabaseGenerated None, so no value generation is assumed for them.",
    "Column types are fixed with TypeName: decimal(18,4) for the UnitPrice columns, datetime2(3) for ShopOrders.PlacedAt, and varchar(32) for ShopProducts.Sku (AnsiString in the mapping), so that parameters and comparisons keep the database types.",
    "String lengths are given with MaxLength as in the table definitions (nvarchar(100), nvarchar(400), nvarchar(200), varchar(32)); NOT NULL columns carry Required and nullable columns are nullable reference or nullable value types.",
    "No navigation properties and no fluent configuration are added: the foreign keys exist only in the database and are not modelled, since the input mapping and the query do not use them.",
    "The HQL FindResult is translated to LINQ, not to SQL, so no SqlQuery file is written. The HQL 'd.DepartmentId < all (subquery)' is read with SQL ALL semantics, where a NULL ParentDepartmentId in the subquery makes the comparison UNKNOWN and the row is excluded, and an empty subquery includes the row. The LINQ form NOT EXISTS (c.DepartmentId > d.DepartmentId AND (c.ParentDepartmentId IS NULL OR d.DepartmentId >= c.ParentDepartmentId)) yields exactly these rows.",
    "The query class is named FindResultQuery, and the method is named FindResult as the source query name.",
    "The source database mapping is assumed to follow the column names exactly as given in the table definitions, so no Column names are changed."
  ]
}
```