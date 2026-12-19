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
    [Column(TypeName = "varchar(255)")]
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

FILE: FindOrderingByAnAggregate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderingByAnAggregateQuery
{
    public static IQueryable FindOrderingByAnAggregate(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new { ProductId = g.Key, Lines = g.Count() })
            .OrderByDescending(x => x.Lines)
            .ThenBy(x => x.ProductId);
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
    "All seven entity classes are kept in one entity file, Shop.cs, in file-scoped namespace Shop; each class is mapped to its table in schema {{schema}} with [Table].",
    "ShopCustomer.CustomerId is the identity key (NHibernate generator identity) and is marked DatabaseGenerated(Identity); the assigned keys of ShopProduct, ShopDepartment and ShopProductLink are marked DatabaseGenerated(None) so EF Core does not treat them as identity.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with [PrimaryKey] in the key order of the NHibernate composite-id.",
    "Non-nullable string properties are marked [Required] and initialised with null! to avoid nullable warnings; nullable strings and the nullable int ParentDepartmentId are kept nullable as in the input.",
    "Sku (NHibernate AnsiString) is mapped to varchar(255), the NHibernate default length; UnitPrice columns are mapped to decimal(19,5), the NHibernate default precision and scale. These TypeName values only influence the SQL types of parameters, not the values read.",
    "DateTime PlacedAt keeps the EF Core default SQL type; no value read by the aggregate query depends on it.",
    "The HQL aggregate is written in LINQ: GroupBy on ProductId, projection to ProductId and Lines = Count(), ordered by Lines descending then ProductId ascending, which translates to GROUP BY with ORDER BY COUNT(*) DESC, ProductId ASC.",
    "The method returns the non-generic IQueryable because the result is an anonymous-type projection; the caller reads ProductId and Lines by name in that order.",
    "The query class is named FindOrderingByAnAggregateQuery because a member cannot share the name of its enclosing class; the method keeps the name FindOrderingByAnAggregate.",
    "No SQL-text query is needed, so no SqlQuery file is produced.",
    "The virtual modifiers of the input properties are kept."
  ]
}
```