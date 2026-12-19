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
    public virtual string Name { get; set; }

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
    public virtual string Description { get; set; }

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
    public virtual string ProductName { get; set; }

    [Required]
    [Column(TypeName = "varchar(max)")]
    public virtual string Sku { get; set; }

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
    public virtual string Name { get; set; }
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

public static class FindOrderingByAnAggregateQueries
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
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are in one file, Shop.cs; the namespace Shop is file-scoped and the using directives that the implicit usings already supply (System, System.Linq, System.Collections.Generic) are omitted.",
    "The query class is named FindOrderingByAnAggregateQueries because a class cannot share the name of its own method (CS0542); the method keeps the name FindOrderingByAnAggregate.",
    "The projection is an anonymous type with members ProductId and Lines, returned as non-generic IQueryable because an anonymous type cannot be named in a generic return type.",
    "Lines is int, matching SQL Server COUNT(*); ProductId is int. Ordering is Lines descending then ProductId ascending, which is total because ProductId is unique per group, so the row order is deterministic.",
    "ShopCustomers.CustomerId is an identity column (generator identity) and is mapped with DatabaseGeneratedOption.Identity.",
    "ShopProducts.ProductId, ShopDepartments.DepartmentId and ShopProductLinks.LinkId use the assigned generator, so they are mapped with DatabaseGeneratedOption.None to stop EF Core from treating them as identity columns.",
    "Composite keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) are declared with the PrimaryKey attribute; their key properties carry DatabaseGeneratedOption.None.",
    "Sku is an AnsiString in the mapping; it is mapped as varchar(max) because the length is unknown. This affects only the type of query parameters, and no query filters on Sku.",
    "Decimal properties (UnitPrice) carry no precision attribute, so EF Core's default decimal mapping applies. It affects only parameter types and possibly a model warning, not the rows read.",
    "Nullable columns Notes, ParentDepartmentId and the nullable reference Notes are declared as nullable C# types; not-null columns are declared as non-nullable with the Required attribute where they are reference types.",
    "Non-nullable reference properties without initializers produce compiler warnings under nullable reference types, which are not errors; they are kept as in the input.",
    "The schema placeholder {{schema}} is written as the schema of every table annotation.",
    "The query is written in LINQ, so no SqlQuery file is produced."
  ]
}
```