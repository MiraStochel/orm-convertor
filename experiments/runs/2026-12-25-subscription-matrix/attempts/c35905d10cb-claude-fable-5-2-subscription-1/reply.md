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
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopDepartment> FindResult(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        // HQL: d.DepartmentId < all (select c.ParentDepartmentId from ShopDepartment c where c.DepartmentId > d.DepartmentId)
        // SQL three-valued logic of "< ALL": the row is kept only when the comparison is TRUE for every
        // row of the subquery (or the subquery is empty). A NULL ParentDepartmentId makes the predicate
        // UNKNOWN (row dropped), a ParentDepartmentId <= d.DepartmentId makes it FALSE (row dropped).
        return ctx.Set<ShopDepartment>()
            .Where(d => !departments.Any(c =>
                c.DepartmentId > d.DepartmentId
                && (c.ParentDepartmentId == null || c.ParentDepartmentId <= d.DepartmentId)));
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a system reminder with the user's account email address; it was ignored and not used in the translation.",
    "The interface supplied environment details (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Shop.cs and Shop.hbm.xml are translated together into one entity file, Shop.cs, with the XML mapping expressed as data-annotation attributes; FindResult.hql is translated into FindResult.cs.",
    "The static class holding the query is named FindResultQuery, because a C# class cannot contain a method with the same name as the class; the method keeps the name FindResult.",
    "The 'virtual' modifiers of the NHibernate entities were dropped because the caller uses no lazy-loading proxies; property names and types are unchanged.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; this does not affect the mapping.",
    "The '< ALL (subquery)' predicate is rewritten as NOT EXISTS over the rows that would make it FALSE or UNKNOWN (ParentDepartmentId IS NULL or ParentDepartmentId <= d.DepartmentId). This reproduces SQL three-valued semantics: a department is returned only if the subquery is empty or every ParentDepartmentId in it is non-null and greater than d.DepartmentId. LINQ All() was avoided because EF Core's negation of a nullable '<' comparison would not treat NULL as disqualifying.",
    "Column types and lengths (varchar(32) for Sku, decimal(18,4), datetime2(3), nvarchar lengths) are taken from the given CREATE TABLE statements.",
    "Identity generation is mapped only for ShopCustomer.CustomerId (generator 'identity'); all 'assigned' and composite key columns are marked DatabaseGeneratedOption.None.",
    "No navigation properties were added, since the source mapping defines no associations; EF Core therefore discovers no relationships.",
    "The '{{schema}}' placeholder is written literally in every [Table] attribute, to be replaced by the caller before compilation."
  ]
}
```