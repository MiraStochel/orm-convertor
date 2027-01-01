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
    public virtual int CustomerId { get; set; }

    [Required]
    public virtual string Name { get; set; } = string.Empty;

    public virtual string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    public virtual int ProductId { get; set; }

    [Required]
    public virtual string Description { get; set; } = string.Empty;

    public virtual int Quantity { get; set; }

    public virtual decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int AllocationId { get; set; }

    public virtual int AllocatedQuantity { get; set; }

    public virtual string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int ProductId { get; set; }

    [Required]
    public virtual string ProductName { get; set; } = string.Empty;

    [Required]
    public virtual string Sku { get; set; } = string.Empty;

    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int DepartmentId { get; set; }

    public virtual int? ParentDepartmentId { get; set; }

    [Required]
    public virtual string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LinkId { get; set; }

    public virtual int FromProductId { get; set; }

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
            .GroupBy(ol => ol.ProductId)
            .Select(g => new { ProductId = g.Key, Lines = g.Count() })
            .OrderByDescending(r => r.Lines)
            .ThenBy(r => r.ProductId);
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic (large language model; exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no separate output file; its classes, tables, keys and column nullability are expressed as attributes in Shop.cs.",
    "Shop.cs holds all seven entity classes in namespace Shop; the entity classes keep their input property names and the virtual modifier.",
    "Every table is mapped with [Table(name, Schema = \"{{schema}}\")]. Column names equal the property names, as in the mapping, so no [Column] attribute is needed.",
    "Single-column keys: ShopCustomer.CustomerId is identity; ShopProduct, ShopDepartment and ShopProductLink keys are assigned, marked DatabaseGenerated None.",
    "Composite keys use [PrimaryKey] on the class; their key properties are marked DatabaseGenerated None, as the mapping has no generator for them.",
    "Not-null string columns carry [Required] and are initialised to string.Empty; nullable columns (Notes, ParentDepartmentId) are nullable CLR types.",
    "No column type names are given (decimal, DateTime, bool, string). The existing database types are assumed to be readable as the default CLR mappings; AnsiString (varchar) for Sku is read as string, and no query compares Sku.",
    "FindResult is translated as LINQ, so no SqlQuery file is needed. The HQL count(*) is taken as a 32-bit integer, so Lines is int; EF Core's Count() returns int.",
    "The method name FindResult equals the name of a class that would hold it, so the holding static class is named FindResultQuery.",
    "The method returns the non-generic IQueryable, as the projection rule requires; the elements are anonymous objects with members ProductId and Lines.",
    "Order: descending by the count, then ascending by ProductId, as in the HQL. ProductId is unique per group, so the order is total.",
    "The query file has no additional using beyond Microsoft.EntityFrameworkCore, since System.Linq and System are implicit usings of the caller and the entity types are in the same namespace.",
    "No DbContext, configuration, connection string or other table was created, as required."
  ]
}
```