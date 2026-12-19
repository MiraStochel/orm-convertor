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

    public virtual string Description { get; set; } = null!;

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

    public virtual string ProductName { get; set; } = null!;

    public virtual string Sku { get; set; } = null!;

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

FILE: FindCaseNestedInAnElseInAProjection.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCaseNestedInAnElseInAProjectionQueries
{
    public static IQueryable FindCaseNestedInAnElseInAProjection(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>().Select(ol => new
        {
            LineNumber = ol.LineNumber,
            Volume = ol.Quantity > 10 ? "bulk" : (ol.Quantity > 5 ? "several" : "single")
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
    "All seven entity classes of Shop.cs are kept in one entity file, Shop.cs, which carries the using directives for System, the DataAnnotations namespaces and Microsoft.EntityFrameworkCore.",
    "The NHibernate mapping Shop.hbm.xml is not a code file of the translation; its table names, schema placeholder, keys, identity generation and nullability are expressed as attributes on the entity classes.",
    "Every table is annotated with Table(name, Schema = \"{{schema}}\").",
    "ShopCustomer.CustomerId is a single identity key: [Key] with DatabaseGeneratedOption.Identity.",
    "ShopProduct, ShopDepartment and ShopProductLink have assigned single keys: [Key] with DatabaseGeneratedOption.None.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation have composite keys expressed with [PrimaryKey] in the mapping order; each key property carries DatabaseGeneratedOption.None.",
    "Non-nullable string properties are initialised with null! to avoid nullable-reference warnings; they are required by convention because they are non-nullable. Nullable columns (Notes, ParentDepartmentId) use nullable types.",
    "The virtual modifiers of the input are kept; they do not change the mapping.",
    "The AnsiString type of ShopProduct.Sku (varchar in the database) is not expressed with a column type attribute, because the length is unknown and the query does not read or compare Sku; EF Core therefore maps it with its default string mapping.",
    "The decimal UnitPrice properties carry no precision attribute because the precision of the database columns is unknown; the query does not use them.",
    "Column names equal property names in every mapping, so no Column attribute is needed.",
    "The query FindCaseNestedInAnElseInAProjection is written in LINQ: ctx.Set<ShopOrderLine>() projected to an anonymous type with LineNumber and Volume; the nested CASE of the HQL is a nested conditional expression that EF Core translates to nested SQL CASE expressions.",
    "The method returns the non-generic IQueryable, because the projection is an anonymous type that cannot be named in a signature; the anonymous type is convertible to IQueryable.",
    "The static class holding the method is named FindCaseNestedInAnElseInAProjectionQueries, because a member cannot share the name of its enclosing type.",
    "No SqlQuery file is produced, because the query is written in LINQ and not as FromSqlRaw or SqlQueryRaw.",
    "The query has no ORDER BY, and the row order is not compared, so no ordering is added."
  ]
}
```