FILE: ShopEntities.cs | CSharpEntity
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
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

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

FILE: FindCastInAConcatenation.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCastInAConcatenationQuery
{
    public static IQueryable FindCastInAConcatenation(DbContext ctx)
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
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written unchanged as the schema of every table, in the Table attributes.",
    "All entity classes are in one file, ShopEntities.cs, in the namespace Shop. The classes keep their names and property names; no property is renamed, since the column names equal the property names.",
    "ShopCustomer.CustomerId is an identity key (DatabaseGenerated Identity), as the identity generator in the mapping says. ShopProduct, ShopDepartment and ShopProductLink have assigned keys (DatabaseGenerated None).",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation have composite keys, mapped with the PrimaryKey attribute at class level and with string property names, because attributes on a class cannot use nameof of its members. No key property is marked identity.",
    "Non-nullable reference properties carry the null-forgiving initializer = null! to avoid nullable warnings; the string properties the mapping marks not-null carry Required. Nullable strings and ParentDepartmentId are nullable.",
    "The mapping gives no string lengths and no decimal precision, so no MaxLength or decimal column type is set; decimal properties use the EF Core default SQL Server type. Sku is typed AnsiString (varchar) in the mapping, but no TypeName is set; it stays the default nvarchar mapping. This affects only parameter types and writes, not the rows returned by the query.",
    "The query is written in LINQ rather than as SQL, so no SqlQuery file is needed.",
    "The HQL cast(UnitPrice as int) is written as (int)p.UnitPrice, which EF Core translates to CAST(... AS int); both truncate the decimal, so the filter selects the same rows.",
    "The HQL concat('#', cast(ProductId as string), ' ', ProductName) is written as string concatenation with ProductId.ToString(), which EF Core translates to SQL string concatenation with an integer-to-text conversion; the text of the label is the same.",
    "FindCastInAConcatenation returns the non-generic IQueryable, because the projection is an anonymous type that cannot be named. The members of each element are ProductId and Label, in that order.",
    "The query class is named FindCastInAConcatenationQuery, since the method name is already FindCastInAConcatenation and the class must be a separate public static class.",
    "The query file does not repeat the implicit usings System, System.Collections.Generic and System.Linq; it only declares Microsoft.EntityFrameworkCore for DbContext."
  ]
}
```