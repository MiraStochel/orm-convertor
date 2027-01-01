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
    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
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

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public virtual DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public virtual bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
    [MaxLength(200)]
    [Column("Description")]
    public virtual string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public virtual int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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

    [MaxLength(400)]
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
    [MaxLength(100)]
    [Column("ProductName")]
    public virtual string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public virtual string Sku { get; set; } = string.Empty;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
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
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = string.Empty;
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => (int)p.UnitPrice > 100)
            .Select(p => new
            {
                p.ProductId,
                Label = "#" + p.ProductId.ToString() + " " + p.ProductName
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model, version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with the [PrimaryKey] attribute in the order of the NHibernate composite-id; their key columns carry DatabaseGenerated None.",
    "ShopCustomer.CustomerId is an identity column (DatabaseGenerated Identity); ShopProduct, ShopDepartment and ShopProductLink keys are assigned (DatabaseGenerated None).",
    "The input has no navigation properties, so no relationships are mapped; the foreign keys of the database stay unmapped in the model and no navigation or fluent configuration was added.",
    "Column types are stated explicitly to match the database: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, varchar(32) for Sku (NHibernate AnsiString); string lengths follow the NVARCHAR sizes through MaxLength.",
    "Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings; the nullable properties map to nullable columns.",
    "The namespace is Shop, as in the input file; the query class is named FindResultQuery because a member cannot carry the name of its enclosing class, and the method keeps the query name FindResult.",
    "The HQL query is written in LINQ, so no SqlQuery file is needed. The cast of UnitPrice to int is written as (int) and is translated to CAST(... AS int), which truncates like the HQL cast.",
    "The string concatenation '#' + ProductId + ' ' + ProductName is written with int.ToString(), which EF Core translates to a SQL text conversion yielding the same text for these positive integer keys.",
    "The query returns a non-generic IQueryable of an anonymous type with members ProductId and Label, as the rule for projections allows.",
    "The using directive for System is omitted because the caller supplies System as an implicit using.",
    "The Shop.hbm.xml mapping is carried entirely by the attributes of Shop.cs, so it has no separate output file. The virtual modifiers of the input are kept; no lazy-loading proxies are used."
  ]
}
```