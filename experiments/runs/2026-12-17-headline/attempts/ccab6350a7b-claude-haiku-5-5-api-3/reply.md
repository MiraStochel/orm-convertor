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
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = string.Empty;

    [MaxLength(400)]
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

    [Column("PlacedAt", TypeName = "datetime2(3)")]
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
    [MaxLength(200)]
    [Column("Description")]
    public virtual string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public virtual int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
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
  "model": "Claude, a large language model by Anthropic (exact version not reliably known to the model itself)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes from Shop.cs are translated into one entity file Shop.cs in namespace Shop; each class is mapped with [Table] and the schema placeholder {{schema}} written literally.",
    "Single-column keys use [Key]; ShopCustomer.CustomerId is identity (DatabaseGeneratedOption.Identity); ShopProduct, ShopDepartment and ShopProductLink keys are assigned (DatabaseGeneratedOption.None), as the NHibernate mapping says.",
    "Composite keys use the class-level [PrimaryKey] attribute in the key order of the composite-id; their key properties are marked DatabaseGeneratedOption.None because the database has no identity on them.",
    "Column types are fixed explicitly to match the SQL: Sku is varchar(32) (NHibernate AnsiString), decimal columns are decimal(18,4), PlacedAt is datetime2(3); other columns use the EF Core defaults for their CLR types, with MaxLength and Required matching the NVARCHAR lengths and NOT NULL constraints.",
    "Nullable columns (Notes, ParentDepartmentId) are mapped to nullable CLR types.",
    "Navigation properties and foreign-key configuration are omitted because no query needs them and the rules forbid fluent configuration; the foreign key columns are kept as plain properties.",
    "The virtual modifier is kept from the input; string properties are initialised with string.Empty to avoid nullable warnings.",
    "The HQL query is translated to LINQ, not to SQL through FromSqlRaw, so no SqlQuery file is produced.",
    "The method is named FindCastInAConcatenation as the query, but its enclosing class is named FindCastInAConcatenationQuery because a member cannot share the name of its enclosing type.",
    "The method returns the non-generic IQueryable because the result is a projection; the projection is an anonymous type with members ProductId and Label.",
    "HQL cast(UnitPrice as int) is translated as (int)p.UnitPrice; both SQL Server CAST and EF Core's translation truncate the decimal toward zero.",
    "HQL cast(ProductId as string) and concat are translated as ToString() and string concatenation with +; both produce the same decimal digits and the same string.",
    "The translation was not compiled or executed; its correctness rests on reasoning about the EF Core 10 and SQL Server 2022 behaviour described above.",
    "The entity file includes using System; and the other using directives it needs, although the caller's implicit usings may already contain System; the duplicate is harmless."
  ]
}
```