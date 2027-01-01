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
    [Column(TypeName = "varchar(max)")]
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

public static class FindResultQueries
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        IQueryable<ShopProduct> products = ctx.Set<ShopProduct>();

        return ctx.Set<ShopOrderLine>()
            .Where(ol => products
                .Where(p => p.UnitPrice > 100m)
                .Select(p => p.ProductId)
                .Contains(ol.ProductId));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the Schema argument of every [Table] attribute.",
    "Every entity class is kept in one file, Shop.cs, with one file-scoped namespace Shop; the ShopOrder-family and ShopProduct-family classes carry no navigation properties, so no relationships or foreign keys are mapped.",
    "ShopCustomer.CustomerId is an identity key (generator identity) and is marked DatabaseGenerated Identity; the other single keys are assigned and marked DatabaseGenerated None.",
    "Composite keys use [PrimaryKey] with the key properties in the order of the NHibernate composite-id; their key properties are marked DatabaseGenerated None so that no value generation is assumed.",
    "not-null properties are mapped as [Required] non-nullable strings or non-nullable value types; nullable columns (Notes, ParentDepartmentId) are nullable types. Non-nullable string properties are initialized with null! only to avoid nullable warnings; this does not change the mapping.",
    "The property and column names are identical, so no [Column] name is given.",
    "The AnsiString type of ShopProduct.Sku is mapped with TypeName varchar(max), because the length of the column is not given. This affects only the store type of parameters, not the rows read.",
    "The decimal columns (ShopOrderLine.UnitPrice, ShopProduct.UnitPrice) are given TypeName decimal(18,2), because precision and scale are not given. This affects only the store type of parameters, not the values read.",
    "The class of the query is named FindResultQueries, because a method named FindResult cannot sit in a class of the same name; the method keeps the name FindResult.",
    "The HQL subquery 'ProductId in (select ... where UnitPrice > 100)' is translated as a LINQ Contains over a subquery of the ShopProduct set, which EF Core renders as IN (SELECT ...). The literal 100 is the decimal 100m, which gives the same comparison.",
    "The query is written in LINQ, so no SqlQuery file is needed.",
    "The query returns tracked ShopOrderLine entities, as the HQL query does; the order of rows is not fixed, as the caller does not compare it."
  ]
}
```