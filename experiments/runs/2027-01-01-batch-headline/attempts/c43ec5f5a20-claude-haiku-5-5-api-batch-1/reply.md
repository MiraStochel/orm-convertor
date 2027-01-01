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
    public virtual string Name { get; set; } = null!;

    public virtual string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

    public virtual int ProductId { get; set; }

    [Required]
    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    [Column(TypeName = "decimal(19,5)")]
    public virtual decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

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
    public virtual string ProductName { get; set; } = null!;

    [Required]
    public virtual string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(19,5)")]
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
    public virtual string Name { get; set; } = null!;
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
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        IQueryable<ShopProduct> products = ctx.Set<ShopProduct>();

        return ctx.Set<ShopOrderLine>()
            .Where(ol => products
                .Where(p => p.UnitPrice > 100)
                .Select(p => p.ProductId)
                .Contains(ol.ProductId));
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes of Shop.cs are written into one entity file Shop.cs in namespace Shop; the HBM mapping file is translated into attributes only, and Shop.hbm.xml has no separate output file.",
    "Each entity file carries its own usings: System (for DateTime, since the entity shape names no implicit usings), System.ComponentModel.DataAnnotations, System.ComponentModel.DataAnnotations.Schema and Microsoft.EntityFrameworkCore (for PrimaryKey).",
    "Table names and schema come from the hbm mapping; every schema is written as {{schema}}.",
    "Composite keys are declared with [PrimaryKey] on the class, with the key property names in the order of the hbm composite-id.",
    "ShopCustomer.CustomerId is an identity column (generator identity); ShopProduct, ShopDepartment and ShopProductLink keys are assigned (generator assigned) and marked DatabaseGenerated None.",
    "Decimal properties (UnitPrice of ShopOrderLine and ShopProduct) are given the column type decimal(19,5), which is the NHibernate default for Decimal on SQL Server; the real column type of the database is assumed to match and, for reads, the type name does not change the rows read.",
    "Sku (NHibernate AnsiString, i.e. varchar) is mapped as a plain C# string (nvarchar parameters in EF Core); no query uses Sku as a parameter, so the row results are not affected.",
    "DateTime (NHibernate datetime) is mapped by the EF Core default (datetime2); reading yields the same values.",
    "Non-nullable reference properties are initialized with null! to avoid nullable warnings; [Required] is added to them, which matches the NOT NULL columns of the hbm mapping.",
    "The virtual modifier of the input properties is kept; no lazy-loading proxies are used.",
    "The query FindResult.hql is translated to the LINQ method FindResult in the static class FindResultQuery, which takes DbContext ctx and no other parameter; the HQL 'in (subquery)' becomes Contains over a subquery of ShopProduct with UnitPrice > 100, and the result is whole ShopOrderLine entities.",
    "The subquery source is captured in a local IQueryable variable so that EF Core translates it as a nested query against the same context.",
    "No SqlQuery file is produced because no query is written as raw SQL.",
    "The names of the classes, properties and the query are kept as in the input; the query method is named FindResult and its static class FindResultQuery, since the class name is free."
  ]
}
```