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
    public string Name { get; set; } = string.Empty;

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
    public string Description { get; set; } = string.Empty;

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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
    public string Name { get; set; } = string.Empty;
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQueries
{
    public static IQueryable<ShopDepartment> FindResult(DbContext ctx)
    {
        var departments = ctx.Set<ShopDepartment>();

        return departments.Where(d => !departments.Any(c =>
            c.DepartmentId > d.DepartmentId &&
            (c.ParentDepartmentId == null || d.DepartmentId >= c.ParentDepartmentId)));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml is translated into data annotations and [PrimaryKey] attributes in Shop.cs; no separate file is produced for it, because only CSharpEntity, CSharpQuery and SqlQuery roles exist and the mapping is fully expressed by attributes.",
    "All seven entity classes are kept in one file, Shop.cs, in namespace Shop; every public class in it is registered by the caller as an entity type.",
    "The virtual modifiers of the NHibernate entities are dropped, since no lazy-loading proxies are used.",
    "Non-nullable string properties are initialized with string.Empty to avoid nullable warnings; this does not change mapping.",
    "ShopCustomer.CustomerId is mapped as an identity column (DatabaseGenerated Identity), matching the generator class identity of the mapping.",
    "ShopProduct.ProductId, ShopDepartment.DepartmentId and ShopProductLink.LinkId are mapped with DatabaseGenerated None, matching the assigned generator; without this EF Core would treat them as identity columns.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with [PrimaryKey] in the key order of the mapping. Composite foreign keys and single foreign keys are not modeled as navigations, because the mapping declares none; the foreign key columns are plain properties.",
    "Column types are made explicit: decimal(18,4) for UnitPrice, varchar(32) for Sku (the AnsiString mapping), datetime2(3) for PlacedAt; lengths are given by MaxLength matching the table definitions.",
    "Nullability follows the table definitions: Notes columns and ParentDepartmentId are nullable, all other columns are required.",
    "The HQL query is translated as a LINQ query named FindResult. The class holding the method is named FindResultQueries, because a member cannot have the same name as its enclosing class and the method name is FindResult.",
    "The HQL 'd.DepartmentId < all (subquery)' is translated by its SQL meaning: a row is returned when no department c has a larger DepartmentId and a ParentDepartmentId for which d.DepartmentId < c.ParentDepartmentId is not true. Because a NULL ParentDepartmentId makes the comparison unknown, the translation tests c.ParentDepartmentId == null explicitly, so that such rows exclude d as in SQL ALL. An empty subquery keeps d, as in SQL ALL.",
    "The query uses a correlated Any subquery on the same set; it is read-only and returns whole ShopDepartment entities; the ordering of rows is not defined and is not part of the translation.",
    "No SqlQuery file is produced, because the query is written in LINQ.",
    "The schema placeholder {{schema}} is written in every Table attribute, as required."
  ]
}
```