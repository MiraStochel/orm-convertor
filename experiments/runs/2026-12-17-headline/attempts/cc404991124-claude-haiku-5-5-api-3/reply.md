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
    [Column("Name")]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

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
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku", TypeName = "varchar(max)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,2)")]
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

FILE: FindQuantifiedComparisonOverAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindQuantifiedComparisonOverAllQueries
{
    public static IQueryable<ShopDepartment> FindQuantifiedComparisonOverAll(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>().Where(d =>
            !ctx.Set<ShopDepartment>().Any(c =>
                c.DepartmentId > d.DepartmentId
                && (c.ParentDepartmentId == null || d.DepartmentId >= c.ParentDepartmentId)));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven tables are in the schema {{schema}}; table names are the mapping's table attributes (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), and column names equal the property names.",
    "Shop.hbm.xml is not translated as a separate file; its mappings are expressed by the attributes in Shop.cs (Table, Key, DatabaseGenerated, Column, Required, PrimaryKey).",
    "All entity classes are placed in one file, Shop.cs, in the namespace Shop, with the using directives they need.",
    "ShopCustomer.CustomerId is an identity column (generator identity). ShopProduct.ProductId, ShopDepartment.DepartmentId and ShopProductLink.LinkId are assigned keys (DatabaseGenerated None). Composite keys use the class-level PrimaryKey attribute.",
    "Properties marked not-null in the mapping are non-nullable or [Required]; the optional ones (Notes, ParentDepartmentId) are nullable.",
    "Non-nullable string properties are initialised with null! to compile cleanly with nullable reference types. The virtual modifier was dropped because no lazy loading or proxies are used.",
    "UnitPrice (decimal) is given the store type decimal(18,2) because the mapping gives no precision; the real precision of the column is unknown.",
    "Sku (AnsiString, no length given) is given the store type varchar(max); the real length of the column is unknown.",
    "The query method FindQuantifiedComparisonOverAll is written in LINQ, so no SqlQuery file is needed. Its containing class is named FindQuantifiedComparisonOverAllQueries because a C# member cannot have the same name as its enclosing class.",
    "The query translates HQL 'd.DepartmentId < all (select c.ParentDepartmentId ... where c.DepartmentId > d.DepartmentId)' with SQL three-valued logic: a department qualifies when no later department has a NULL ParentDepartmentId and no later department has ParentDepartmentId <= DepartmentId. A plain LINQ All() would translate to NOT EXISTS and would not exclude rows with NULL parents, so the query uses an explicit NOT EXISTS with 'ParentDepartmentId == null ||' to keep the NULL behaviour of the source.",
    "The entity class ShopProductLink, which has no use in the query, is registered as an entity type like the others, as the rules require.",
    "The model name in this report is given as Claude by Anthropic; I did not verify the exact version."
  ]
}
```