FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
    [Column("Name", TypeName = "nvarchar(100)")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes", TypeName = "nvarchar(400)")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
    [Column("Description", TypeName = "nvarchar(200)")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
    [Column("Notes", TypeName = "nvarchar(400)")]
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName", TypeName = "nvarchar(100)")]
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
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
    public ShopDepartment? parent { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name", TypeName = "nvarchar(100)")]
    public string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        // Hibernate renders concat on SQL Server with the '+' operator: a NULL argument yields NULL.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
    }

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        const string sql =
            "SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName], " +
            "(SELECT STRING_AGG(CAST(ol.[Description] AS nvarchar(max)), N'; ') " +
            "WITHIN GROUP (ORDER BY ol.[LineNumber] ASC, ol.[CompanyId] ASC, ol.[OrderId] ASC) " +
            "FROM [{{schema}}].[ShopOrderLines] AS ol " +
            "WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions] " +
            "FROM [{{schema}}].[ShopProducts] AS p " +
            "WHERE p.[UnitPrice] > 20";

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(CAST(ol.[Description] AS nvarchar(max)), N'; ')
               WITHIN GROUP (ORDER BY ol.[LineNumber] ASC, ol.[CompanyId] ASC, ol.[OrderId] ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        // SQL SUM over only NULLs yields NULL; EF Core would coalesce it to 0, hence the MAX guard.
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Max(d => d.ParentDepartmentId) == null
                    ? (int?)null
                    : g.Sum(d => d.ParentDepartmentId)
            });
    }
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        // concat(...) is NULL when Notes is NULL, and NULL LIKE '%e%' is not true.
        return ctx.Set<ShopCustomer>()
            .Where(c => c.Notes != null && EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Name = c.Name
            });
    }
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public sealed class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }

    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        const string sql =
            "SELECT a.[CompanyId] AS [CompanyId], a.[OrderId] AS [OrderId], a.[LineNumber] AS [LineNumber], " +
            "STRING_AGG(CAST(a.[Notes] AS nvarchar(max)), N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes] " +
            "FROM [{{schema}}].[ShopOrderLineAllocations] AS a " +
            "GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]";

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.[CompanyId] AS [CompanyId], a.[OrderId] AS [OrderId], a.[LineNumber] AS [LineNumber],
       STRING_AGG(CAST(a.[Notes] AS nvarchar(max)), N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        // A product without links has a NULL sum in SQL, so the comparison is not true: require a link.
        return ctx.Set<ShopProduct>()
            .Where(p => ctx.Set<ShopProductLink>().Any(l => l.FromProductId == p.ProductId)
                        && p.ProductId >= ctx.Set<ShopProductLink>()
                            .Where(l => l.FromProductId == p.ProductId)
                            .Sum(l => l.LinkId))
            .Select(p => new
            {
                ProductId = p.ProductId
            });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        // coalesce(concat(Name, ' (', Notes, ')'), Name): the concat is NULL exactly when Notes is NULL.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = c.Notes == null ? c.Name : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a 'userEmail' context item (the user's email address). It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "Hibernate 7 renders HQL concat() on SQL Server with the '+' operator, so concat with a NULL argument (Notes) yields NULL. The translations therefore make the NULL case explicit (CASE on Notes IS NULL) rather than rely on how EF Core translates string concatenation.",
    "FindDisplayNames: coalesce(concat(...), Name) becomes Name when Notes is NULL and Name + ' (' + Notes + ')' otherwise.",
    "FindCustomersByLabel: rows with NULL Notes are excluded, because NULL LIKE '%e%' is not true. LIKE runs in the database with the database collation, as in the source.",
    "listagg ... within group is rendered as T-SQL STRING_AGG ... WITHIN GROUP, which skips NULL values and returns NULL when there are no non-NULL inputs. Because EF Core's string.Join translation coalesces NULLs to empty strings, these two queries are written as raw SQL through Database.SqlQueryRaw with unmapped result classes nested in the query classes.",
    "STRING_AGG arguments are cast to nvarchar(max) to avoid the 8000-byte limit and keep Unicode. If Hibernate casts to varchar(max) instead, results could differ only for characters outside the database code page.",
    "FindProductLineDescriptions: ORDER BY LineNumber alone is not deterministic when one product appears on lines with the same number in different orders. CompanyId and OrderId were added as tie-breakers; the source order is unspecified in that case.",
    "FindParentSumByName: SUM over only NULLs returns NULL in SQL. A MAX(...) IS NULL guard reproduces this, because EF Core coalesces Sum to 0. The value is exposed as int? while Hibernate returns Long; the values are equal.",
    "FindProductsAtOrAboveLinkSum: products without links get a NULL sum and are excluded. This is reproduced with an EXISTS condition, so EF Core's possible COALESCE(SUM, 0) has no effect. The single column is returned as an anonymous object with member ProductId.",
    "The Java @IdClass helper classes are not translated; composite keys are declared with [PrimaryKey]. Java Integer key and column fields map to int (or int? where the column is nullable), and BigDecimal maps to decimal with column type decimal(18,4).",
    "Single-column integer keys other than ShopCustomers.CustomerId (an IDENTITY column) are marked DatabaseGeneratedOption.None, matching the input, which has no @GeneratedValue on them.",
    "ShopDepartment keeps both the ParentDepartmentId property and the navigation 'parent' (lowercase, as in the input), linked with [ForeignKey].",
    "ShopOrders has no entity in the input and is not mapped. No navigations or relationships beyond those in the input were added.",
    "Query result rows are compared without regard to order; none of the source queries has an ORDER BY."
  ]
}
```