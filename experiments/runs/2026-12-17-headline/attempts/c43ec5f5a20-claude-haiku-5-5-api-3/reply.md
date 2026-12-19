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
    [Column(TypeName = "varchar")]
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

FILE: FindSubqueryAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindSubqueryAsTheRightSideOfInQuery
{
    public static IQueryable<ShopOrderLine> FindSubqueryAsTheRightSideOfIn(DbContext ctx)
    {
        IQueryable<int> productIds = ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 100m)
            .Select(p => p.ProductId);

        return ctx.Set<ShopOrderLine>()
            .Where(ol => productIds.Contains(ol.ProductId));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are written into one file, Shop.cs, in the namespace Shop; the caller registers all seven public classes as entity types.",
    "Every table is written as Schema = \"{{schema}}\" in its Table attribute; table names are those given in the hbm.xml mapping.",
    "Column names equal the property names, so no Column names are written except the type name for Sku.",
    "ShopCustomers.CustomerId is an identity column (generator identity), mapped with DatabaseGeneratedOption.Identity and [Key].",
    "ShopProducts.ProductId, ShopDepartments.DepartmentId and ShopProductLinks.LinkId use assigned generators, mapped with [Key] and DatabaseGeneratedOption.None.",
    "The composite keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations have no generator in the NHibernate mapping (assigned), so they are mapped with [PrimaryKey] and DatabaseGeneratedOption.None on each key property.",
    "Sku is an AnsiString in NHibernate, mapped as varchar through Column(TypeName = \"varchar\"); no length is given in the input, so none is written.",
    "No decimal precision or scale is declared for UnitPrice; the column type of the existing database is unknown and does not affect reads.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings, and those mapped not-null carry [Required]; neither changes what is read.",
    "The HQL subquery is translated to a LINQ Contains over an IQueryable<int> of ProductId values, which EF Core renders as IN (SELECT ...). ProductId is not nullable, so NULL handling is the same as in HQL.",
    "The literal 100 of the HQL is written as 100m, because UnitPrice is a decimal.",
    "The query class is named FindSubqueryAsTheRightSideOfInQuery, because a C# class cannot share the name of its own method.",
    "No SQL query file is needed, because the query is written in LINQ.",
    "The query was not run; the row comparison is left to the caller, and the order of rows is not compared as the task states."
  ]
}
```