FILE: Shop.cs | CSharpEntity
```csharp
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    [Column(TypeName = "datetime")]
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
    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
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
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(255)")]
    public virtual string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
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

public sealed class FindResultRow
{
    public int ProductId { get; set; }

    public int Lines { get; set; }
}

public static class FindResultQuery
{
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
  "model": "Claude, a large language model by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The hbm.xml mapping is translated into attributes on the entity classes; no separate mapping file is produced, because the spec allows only attribute mapping and no configuration.",
    "Every table is annotated with Schema = \"{{schema}}\" as required.",
    "Each entity class is a public class in namespace Shop with the same name as in the input; all entity classes are kept in one file, Shop.cs.",
    "ShopCustomer uses an identity key (DatabaseGeneratedOption.Identity); ShopProduct, ShopDepartment and ShopProductLink use assigned keys (DatabaseGeneratedOption.None), so EF Core does not treat them as identity.",
    "Composite keys are declared with [PrimaryKey] on the class, and every key property carries DatabaseGeneratedOption.None.",
    "Not-null string properties carry [Required]; nullable string properties (Notes) and the nullable int ParentDepartmentId are left without [Required].",
    "The column type of decimal properties is declared as decimal(18,2), because the mapping gives no precision or scale. Reads return the stored values unchanged.",
    "The column type of PlacedAt is declared as datetime, because NHibernate's DateTime type maps to datetime on SQL Server by default. Reads return the stored values unchanged.",
    "The column type of Sku is declared as varchar(255), from NHibernate's default length for AnsiString, because no length is given in the mapping. Reads return the stored values unchanged.",
    "The virtual modifiers of the input are kept; no lazy-loading proxies are configured, so they have no effect.",
    "FindResult is translated to LINQ, so no file of role SqlQuery is needed.",
    "FindResult returns IQueryable<FindResultRow>, a named class in the query file, instead of an anonymous type, because a public method cannot return an anonymous type in a typed signature. FindResultRow is not an entity type and is not registered; it is public only because the caller may read its properties.",
    "The count(*) of the HQL query is int in SQL Server and in the C# result, so Lines is int.",
    "The ordering of FindResult is expressed as OrderByDescending(count) then ThenBy(ProductId) before the projection, so EF Core translates it to ORDER BY COUNT(*) DESC, ProductId ASC on the grouped query. ProductId is unique within the groups, so the order is total.",
    "The static class holding the query method is named FindResultQuery; the method is named FindResult as in the input.",
    "The nullable-context warnings for non-nullable string properties are avoided with the null-forgiving initializer = null!, which does not change the mapping."
  ]
}
```