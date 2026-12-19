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
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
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
            .Where(p => p.UnitPrice > 100)
            .Select(p => p.ProductId);

        return ctx.Set<ShopOrderLine>()
            .Where(ol => productIds.Contains(ol.ProductId));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes are in one entity file, Shop.cs, in the file-scoped namespace Shop, mapped with data annotations only; the .hbm.xml file is not translated into a file of its own because the mapping is expressed by the attributes.",
    "The 'virtual' modifiers of the NHibernate entities are dropped because EF Core needs no proxies here; no navigation properties are added, since the query does not use them.",
    "Reference-type properties that are non-nullable use the initializer '= null!' to avoid nullable warnings; their NOT NULL status is also stated with [Required] and [MaxLength].",
    "Single-column keys are mapped with [Key]. ShopCustomers.CustomerId is an identity column (DatabaseGenerated Identity). The assigned keys ShopProducts.ProductId, ShopDepartments.DepartmentId and ShopProductLinks.LinkId are marked DatabaseGenerated None.",
    "Composite keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations are declared with [PrimaryKey] on the class, in the key order of the SQL primary constraints.",
    "Column types are kept as in the SQL: Sku is varchar(32) (TypeName set, so it is not read as nvarchar), UnitPrice columns are decimal(18,4), PlacedAt is datetime2(3); Notes and ParentDepartmentId are nullable.",
    "Foreign keys of the database are not mapped as navigations or relationships; the database enforces them and the query does not need them.",
    "The HQL query is written in LINQ: ctx.Set<ShopProduct>() filtered by UnitPrice > 100 and projected to ProductId, used through IQueryable.Contains in ctx.Set<ShopOrderLine>(). EF Core translates this to ProductId IN (SELECT ... ), the same as the HQL 'in (select ...)'. Because of this, no SqlQuery file is needed.",
    "The query class is named FindSubqueryAsTheRightSideOfInQuery, and the method FindSubqueryAsTheRightSideOfIn takes DbContext ctx only, as the caller specifies; the method returns IQueryable<ShopOrderLine> without running it.",
    "The query does not add AsNoTracking, so the rows are tracked entities as in an NHibernate session; the row order is not specified, as the caller does not compare it.",
    "The schema placeholder {{schema}} is written in every table annotation as instructed."
  ]
}
```