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
[PrimaryKey("CompanyId", "OrderId")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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

public static class FindSubqueryAsTheRightSideOfInQueries
{
    public static IQueryable<ShopOrderLine> FindSubqueryAsTheRightSideOfIn(DbContext ctx)
    {
        IQueryable<int> expensiveProductIds = ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 100)
            .Select(p => p.ProductId);

        return ctx.Set<ShopOrderLine>()
            .Where(ol => expensiveProductIds.Contains(ol.ProductId));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not identified by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are placed in one file, Shop.cs, in namespace Shop, with the names and virtual properties of the input kept.",
    "Every table is mapped with [Table(name, Schema = \"{{schema}}\")]; table names are taken from the hbm.xml table attributes.",
    "ShopCustomer.CustomerId is an identity key (DatabaseGeneratedOption.Identity); ShopProduct, ShopDepartment and ShopProductLink keys are assigned (DatabaseGeneratedOption.None), as the generator class 'assigned' states.",
    "Composite keys use the class-level [PrimaryKey] attribute with the property names in the order of the composite-id, and every key column is marked DatabaseGeneratedOption.None so that no identity is assumed on a composite key.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; this has no effect on the mapping. Properties declared not-null in the hbm.xml (and the non-nullable string properties) carry [Required].",
    "The length of Sku is not given in the input; it is mapped to the SQL type varchar(max) so that the AnsiString mapping (non-Unicode varchar) is kept without guessing a length. The other string columns keep the EF Core default of nvarchar.",
    "No explicit decimal precision and scale are given for UnitPrice, so the EF Core default is used; reading values is unaffected by this choice and the comparison p.UnitPrice > 100 is evaluated by SQL Server.",
    "The HQL query 'from ShopOrderLine ol where ol.ProductId in (select p.ProductId from ShopProduct p where p.UnitPrice > 100)' is written in LINQ as a Where with Contains over an IQueryable<int> subquery, so no SqlQuery file is needed.",
    "The query class is named FindSubqueryAsTheRightSideOfInQueries because a member cannot have the same name as its enclosing type (C# CS0542); the public static method keeps the name FindSubqueryAsTheRightSideOfIn, and the file is named FindSubqueryAsTheRightSideOfIn.cs.",
    "The query returns whole ShopOrderLine entities, read by their properties; row order is not specified and is not compared.",
    "No tool, web search, file access or code execution was used; no external source or saved context was consulted."
  ]
}
```