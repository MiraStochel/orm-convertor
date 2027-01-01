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
    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Required]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;

    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime")]
    public virtual DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public virtual bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [Column("Description")]
    public virtual string Description { get; set; } = null!;

    [Column("Quantity")]
    public virtual int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(19, 5)")]
    public virtual decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("AllocationId")]
    public virtual int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public virtual int AllocatedQuantity { get; set; }

    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku", TypeName = "varchar(255)")]
    public virtual string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(19, 5)")]
    public virtual decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [Required]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public virtual int LinkId { get; set; }

    [Column("FromProductId")]
    public virtual int FromProductId { get; set; }

    [Column("ToProductId")]
    public virtual int ToProductId { get; set; }
}
```

FILE: FindResultRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindResultRow
{
    public int ProductId { get; set; }

    public string Label { get; set; } = null!;
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => (int)p.UnitPrice > 100)
            .Select(p => new FindResultRow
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
  "model": "Claude (Anthropic large language model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written in the Table attribute of every entity class, as required.",
    "Composite keys are declared with the [PrimaryKey] attribute on the class, and each key property carries DatabaseGenerated None, because EF Core applies no identity to composite keys and the NHibernate mapping uses no generator for them.",
    "ShopCustomer.CustomerId uses the identity generator, so it is mapped as DatabaseGenerated Identity; the other single-key entities use the assigned generator and are mapped as DatabaseGenerated None.",
    "Nullability follows the input: non-nullable reference types are required columns, and string? properties are nullable columns. The [Required] attribute repeats what the non-nullable type already implies.",
    "Sku is NHibernate AnsiString, so it is mapped to varchar; the length 255 is an assumption because the real column length is not given. The length does not change the rows read or the results of the query.",
    "PlacedAt is mapped to the SQL type datetime, and UnitPrice to decimal(19, 5), following NHibernate's default type mappings. These are assumptions about the existing columns; they affect only how EF Core types parameters, and FindResult has no parameters.",
    "FindResult: the HQL cast(p.UnitPrice as int) is written as (int)p.UnitPrice, which EF Core translates to a SQL CAST that truncates, as the HQL does. The HQL concat with cast(ProductId as string) is written as string concatenation with ProductId.ToString(); ProductName is not null, so the NULL behaviour of the concatenation does not differ.",
    "The projection class FindResultRow is placed in its own entity-role file and marked [NotMapped], so the caller does not register it as an entity type, and the query method can return IQueryable<FindResultRow> with named members ProductId and Label.",
    "The query class is named FindResultQuery, and its method is named FindResult as the query name requires; the method takes DbContext ctx and no other parameter, because the HQL has no parameters.",
    "The query is written in LINQ, so no SqlQuery file is needed.",
    "The DateTime property and the other non-string, non-decimal properties need no explicit SQL type, because EF Core's defaults (bit for bool, int for int) match the NHibernate mappings."
  ]
}
```