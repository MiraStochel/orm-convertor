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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQueries
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => (int)p.UnitPrice > 100)
            .Select(p => new
            {
                ProductId = p.ProductId,
                Label = "#" + p.ProductId.ToString() + " " + p.ProductName
            });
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
    "Entity classes are kept in one file, Shop.cs; their names, property names and namespace Shop are kept.",
    "Each table name is the NHibernate table attribute value, in the schema placeholder {{schema}}.",
    "Composite keys use [PrimaryKey] with the key properties in the order of the NHibernate composite-id; their key properties are marked DatabaseGenerated None, so EF Core does not treat them as identity columns.",
    "ShopCustomer.CustomerId is the identity key (generator class identity); ShopProduct, ShopDepartment and ShopProductLink keys are assigned keys and are marked DatabaseGenerated None.",
    "Non-nullable reference-type properties carry [Required] and = null!, matching NHibernate not-null; nullable properties are declared as string? or int? matching the absence of not-null.",
    "ShopProduct.Sku is AnsiString in the source, so it is mapped with TypeName varchar(max); the actual length of the existing column is unknown, and Sku is not used by the query.",
    "Decimal properties use the EF Core default decimal(18,2) convention because the source names no precision or scale; the query applies the cast on the column, so the scale does not change its rows.",
    "DateTime properties use the default datetime2 type of EF Core; the source names no SQL type, and PlacedAt is not used by the query.",
    "Strings without an explicit type use the default nvarchar(max) of EF Core.",
    "The virtual modifiers of the source are kept; no lazy-loading proxies are used, so they have no effect.",
    "The HQL query is translated to LINQ over ctx.Set<ShopProduct>(), so no SqlQuery file is needed.",
    "The HQL predicate cast(p.UnitPrice as int) > 100 becomes (int)p.UnitPrice > 100, which EF Core translates to CAST(... AS int) and truncates as the SQL server does.",
    "The HQL concat('#', cast(ProductId as string), ' ', ProductName) becomes a string concatenation; the integer is converted with ToString(), which EF Core translates to a CAST to nvarchar. ProductName is not-null, so NULL handling of concat does not differ.",
    "The method returns a non-generic IQueryable because the projection is an anonymous type, which a public method cannot return by name; the caller reads ProductId and Label by name.",
    "The query class is named FindResultQueries, because a class may not have the same name as its member method FindResult.",
    "The query file adds using System.Linq explicitly; the implicit usings of the caller cover it as well."
  ]
}
```