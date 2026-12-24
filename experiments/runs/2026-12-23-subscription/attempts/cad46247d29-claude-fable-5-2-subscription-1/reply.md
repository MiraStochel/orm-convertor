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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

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

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? Parent { get; set; }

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

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        // HQL implicit join d.Parent is an INNER JOIN: departments without a parent are not returned.
        return ctx.Set<ShopDepartment>()
            .Join(ctx.Set<ShopDepartment>(),
                d => d.ParentDepartmentId,
                p => (int?)p.DepartmentId,
                (d, p) => new { DepartmentId = d.DepartmentId, ParentName = p.Name });
    }
}
```

FILE: FindAverageByProduct.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        // NHibernate renders avg(ol.Quantity) as AVG over the INT column (integer average, truncated)
        // and reads the value as Double. SUM / COUNT in integer arithmetic gives the same value.
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = (double)(g.Sum(ol => ol.Quantity) / g.Count())
            });
    }
}
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        // SQL SUM over no rows is NULL (EF Core's Sum alone would give 0); NHibernate reads sum(int) as Int64.
        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = ctx.Set<ShopOrderLine>()
                        .Any(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    ? (long?)ctx.Set<ShopOrderLine>()
                        .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                        .Sum(ol => ol.Quantity)
                    : null
            });
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        // avg(ol.Quantity) is an integer (truncated) average on SQL Server: SUM / COUNT in integer arithmetic.
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Sum(ol => ol.Quantity) / g.Count() > 5)
            .Select(g => new { ProductId = g.Key });
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        // NHibernate's SQL Server dialects render concat(...) with the + operator: a NULL Notes gives a NULL Label.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        // HQL implicit join d.Parent is an INNER JOIN: departments without a parent are not returned.
        return ctx.Set<ShopDepartment>()
            .Join(ctx.Set<ShopDepartment>(),
                d => d.ParentDepartmentId,
                p => (int?)p.DepartmentId,
                (d, p) => new { d, p })
            .Where(x => x.p.Name != "Tools")
            .Select(x => new { DepartmentId = x.d.DepartmentId, Name = x.d.Name });
    }
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        // avg(x.Quantity) is an integer average on SQL Server (truncated toward zero).
        // Truncating the floating-point average gives the same value and stays NULL over an empty table.
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= Math.Truncate(ctx.Set<ShopOrderLine>().Average(x => x.Quantity)))
            .Select(ol => new { LineNumber = ol.LineNumber, Quantity = ol.Quantity });
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        // SQL SUM is NULL when every ParentDepartmentId of the group is NULL (EF Core's Sum alone would give 0);
        // NHibernate reads sum(int) as Int64.
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Max(d => d.ParentDepartmentId) == null
                    ? (long?)null
                    : (long?)g.Sum(d => d.ParentDepartmentId)
            });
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
    "The interface attached a system reminder with the user's e-mail address; it was ignored and is not used anywhere in the answer.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored, except that the model name is used for the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.7.0 and EF Core 10 behaviour.",
    "The NHibernate session uses one of the SQL Server dialects of the MsSql2000Dialect family (for example MsSql2012Dialect), and the queries go through the default AST HQL translator.",
    "HQL implicit joins (d.Parent.Name in the select or where clause) are rendered as INNER JOINs, so departments without a parent are not returned by FindDepartmentParents and FindDepartmentsNotUnderTools. They are translated as explicit inner joins on ParentDepartmentId = DepartmentId.",
    "NHibernate renders avg(ol.Quantity) as AVG over the INT column without a cast, so SQL Server returns an integer average truncated toward zero, which NHibernate reads as a Double. FindAverageByProduct and FindBusyProducts therefore use SUM / COUNT in integer arithmetic, and AverageQuantity is returned as a double.",
    "FindLinesAtOrAboveAverage uses the truncated floating-point average (ROUND(AVG(CAST(.. AS float)), 0, 1)), which equals the integer average for any data whose INT sum does not overflow and avoids a division by zero over an empty table.",
    "NHibernate types sum(int) as Int64 and returns NULL where SQL SUM is NULL (no rows in FindBulkQuantities, only NULL parent ids in FindParentSumByName). EF Core's Sum would give 0, so both queries guard it with a conditional and return a nullable long.",
    "The SQL Server dialects of NHibernate render concat(a, b, c, d) with the + operator, so with CONCAT_NULL_YIELDS_NULL on, Label is NULL when Notes is NULL. The translation makes this explicit with a conditional.",
    "Each .hql file X.hql is translated into the file X.cs with the static class XQuery and the static method X, because a C# method cannot carry the name of its enclosing class.",
    "Shop.hbm.xml has no file of its own: its mapping is carried by the attributes in Shop.cs.",
    "The virtual modifiers, [Serializable] and the Equals/GetHashCode overrides needed by NHibernate for composite ids are dropped, as in the worked example.",
    "ShopDepartment.Parent is mapped as an optional self-referencing navigation over the foreign key property ParentDepartmentId. No other navigations are introduced, so no other relationships exist in the model.",
    "None of the source queries has an ORDER BY, so the row order is unspecified and the caller is assumed to compare the rows as a set."
  ]
}
```