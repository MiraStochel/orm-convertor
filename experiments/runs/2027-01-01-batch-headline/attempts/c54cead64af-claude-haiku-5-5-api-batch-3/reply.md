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
    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Required]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;

    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Column("PlacedAt")]
    public virtual DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public virtual bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [Column("Description")]
    public virtual string Description { get; set; } = null!;

    [Column("Quantity")]
    public virtual int Quantity { get; set; }

    [Column("UnitPrice")]
    public virtual decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Column("AllocationId")]
    public virtual int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public virtual int AllocatedQuantity { get; set; }

    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public virtual string Sku { get; set; } = null!;

    [Column("UnitPrice")]
    public virtual decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [Required]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public virtual int LinkId { get; set; }

    [Column("FromProductId")]
    public virtual int FromProductId { get; set; }

    [Column("ToProductId")]
    public virtual int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new
            {
                LineNumber = ol.LineNumber,
                Volume = ol.Quantity > 10 ? "bulk" : ol.Quantity > 5 ? "several" : "single"
            });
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
    "The entity classes are all in one file, Shop.cs, in the file-scoped namespace Shop; the mapping of Shop.hbm.xml is carried by the attributes of that file.",
    "Each table is named in [Table] with Schema = \"{{schema}}\", as the input schema is the placeholder.",
    "ShopCustomer.CustomerId is an identity key (NHibernate generator 'identity'), mapped with DatabaseGeneratedOption.Identity. The other single keys (ShopProduct, ShopDepartment, ShopProductLink) have generator 'assigned' and are mapped with DatabaseGeneratedOption.None.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with [PrimaryKey] in the order of the key-property elements of the hbm file; no value generation is declared for them.",
    "Properties of the input that are not nullable (not-null=\"true\") are marked [Required] when they are strings, and non-nullable strings are initialised with null! to satisfy nullable reference types; value-type properties are non-nullable by their type.",
    "Column names equal property names, as in the hbm file; no column type is declared except by default. The String and Decimal, DateTime, Boolean and Int32 types take the Entity Framework Core defaults (nvarchar(max), decimal(18,2), datetime2, bit, int). The AnsiString mapping of Sku (varchar) is not reproduced; no query compares or passes a parameter for Sku, so the rows returned are unaffected.",
    "The virtual keyword of the input properties is kept; it has no effect because no proxies are used.",
    "The HQL query FindResult is written as a LINQ projection over ctx.Set<ShopOrderLine>() with a conditional expression that the provider translates to a SQL CASE expression. The nested CASE of the HQL maps to the nested conditional in the same order (more than 10, then more than 5, else single).",
    "The method FindResult returns the non-generic IQueryable, because the projection is an anonymous type that cannot be named in a signature. Its members are LineNumber and Volume, in that order.",
    "The static class of the query is named FindResultQuery, because a class cannot share the name of its member FindResult.",
    "No SqlQuery file is produced, because the query is written in LINQ and not as FromSqlRaw or SqlQueryRaw.",
    "The entity and query files use the using directives they need; the Microsoft.EntityFrameworkCore using in Shop.cs serves the [PrimaryKey] attribute, and the one in FindResult.cs serves DbContext."
  ]
}
```