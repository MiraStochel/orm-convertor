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

    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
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

    public virtual string ProductName { get; set; } = null!;

    [Column(TypeName = "varchar(255)")]
    public virtual string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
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
    public sealed class FindResultRow
    {
        public int ProductId { get; set; }

        public int Lines { get; set; }
    }

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Select(g => new FindResultRow
            {
                ProductId = g.Key,
                Lines = g.Count()
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL query FindResult is translated to LINQ, so no SqlQuery file is needed.",
    "The projection class FindResultRow is nested in the static class FindResultQuery, so the query file keeps one public static class and the row type is not registered as an entity.",
    "The grouping is ordered by g.Count() descending and then by the key ascending before projection, which gives ORDER BY COUNT(*) DESC, ProductId ASC in SQL.",
    "The entity classes are all in one file, Shop.cs; the query is in FindResult.cs.",
    "Table names and the schema placeholder {{schema}} come from the hbm.xml mapping; composite keys use [PrimaryKey] and the listed key order.",
    "ShopCustomer.CustomerId is identity-generated; the assigned keys of ShopProduct, ShopDepartment and ShopProductLink are marked DatabaseGeneratedOption.None.",
    "Nullability follows the input: non-nullable reference types map to NOT NULL columns and nullable ones to NULL columns. Non-nullable string properties get the null-forgiving initializer '= null!' only to avoid compiler warnings; this does not change the mapping.",
    "UnitPrice properties are given decimal(18, 2) explicitly. The hbm.xml file gives no precision; this equals the EF Core default, so it is an assumption about the existing column.",
    "Sku is given varchar(255) because the hbm.xml type is AnsiString and NHibernate's default length is 255. The real column length is unknown and is not used by FindResult.",
    "Other string and DateTime properties are left with EF Core defaults (nvarchar(max), datetime2) because the input gives no lengths or SQL types and none of them is used by FindResult.",
    "The 'using System;' directive is kept in the entity file although System is implicit; it is harmless.",
    "No query file needs the System.Linq directive because it is an implicit using of the caller."
  ]
}
```