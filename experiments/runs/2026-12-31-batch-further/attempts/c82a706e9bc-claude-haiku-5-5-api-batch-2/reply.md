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

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? Parent { get; set; }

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

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new { CustomerId = c.CustomerId, Label = c.Name + " (" + c.Notes + ")" });
    }
}
```

FILE: FindProductLineDescriptionsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class FindProductLineDescriptionsRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}

public static class FindProductLineDescriptionsQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId,
               p.ProductName AS ProductName,
               (SELECT STRING_AGG(ol.Description, N'; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
                FROM [{{schema}}].[ShopOrderLines] ol
                WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
        FROM [{{schema}}].[ShopProducts] p
        WHERE p.UnitPrice > 20
        """;

    public static IQueryable<FindProductLineDescriptionsRow> FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindProductLineDescriptionsRow>(Sql);
    }
}
```

FILE: FindProductLineDescriptionsQuery.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId,
       p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, N'; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM [{{schema}}].[ShopOrderLines] ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM [{{schema}}].[ShopProducts] p
WHERE p.UnitPrice > 20
```

FILE: FindParentSumByNameQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new { Name = g.Key, ParentSum = g.Sum(d => (long?)d.ParentDepartmentId) });
    }
}
```

FILE: FindCustomersByLabelQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => (c.Name + " " + c.Notes).Contains("e"))
            .Select(c => new { CustomerId = c.CustomerId, Name = c.Name });
    }
}
```

FILE: FindAllocationNotesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class FindAllocationNotesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}

public static class FindAllocationNotesQuery
{
    private const string Sql = """
        SELECT a.CompanyId AS CompanyId,
               a.OrderId AS OrderId,
               a.LineNumber AS LineNumber,
               STRING_AGG(a.Notes, N'; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
        FROM [{{schema}}].[ShopOrderLineAllocations] a
        GROUP BY a.CompanyId, a.OrderId, a.LineNumber
        """;

    public static IQueryable<FindAllocationNotesRow> FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindAllocationNotesRow>(Sql);
    }
}
```

FILE: FindAllocationNotesQuery.sql | SqlQuery
```sql
SELECT a.CompanyId AS CompanyId,
       a.OrderId AS OrderId,
       a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, N'; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM [{{schema}}].[ShopOrderLineAllocations] a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber
```

FILE: FindProductsAtOrAboveLinkSumQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => ctx.Set<ShopProductLink>()
                    .Where(l => l.FromProductId == p.ProductId)
                    .Any()
                && p.ProductId >= ctx.Set<ShopProductLink>()
                    .Where(l => l.FromProductId == p.ProductId)
                    .Sum(l => (long)l.LinkId))
            .Select(p => new { ProductId = p.ProductId });
    }
}
```

FILE: FindDisplayNamesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = (c.Name + " (" + c.Notes + ")") ?? c.Name
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate renders concat(...) on SQL Server with the + operator, so a NULL argument (Notes) makes the whole result NULL under CONCAT_NULL_YIELDS_NULL ON. The translation uses + as well. FindDisplayNames therefore falls back to Name through coalesce when Notes is NULL.",
    "Hibernate renders listagg(...) within group (order by ...) on SQL Server as STRING_AGG(...) WITHIN GROUP (ORDER BY ...). STRING_AGG skips NULL inputs and returns NULL for an empty or all-NULL group; the raw SQL relies on the same behaviour.",
    "EF Core cannot translate STRING_AGG to LINQ, so FindProductLineDescriptions and FindAllocationNotes use SqlQueryRaw with the SQL also written to a .sql file. Their result types are public sealed DTO classes declared in the query files; they are not entity types and are not registered.",
    "SqlQueryRaw<T> is assumed to accept a result type that is not part of the model (EF Core 10 ad-hoc keyless query). The DTOs have no key and no configuration.",
    "The raw SQL has no trailing semicolon, because EF Core wraps the statement in a subquery.",
    "FindProductLineDescriptions orders by LineNumber only, as the source does. Rows of different orders with equal LineNumber are tied, so the order of their descriptions inside Descriptions is undefined in the source and may differ here; no tie-breaker was added.",
    "Hibernate types sum(integer) as Long. The translations sum as bigint (long? and long casts) so that no int overflow occurs; this differs from SQL Server SUM(int) only where the source would fail with an overflow error.",
    "FindParentSumByName: NULL ParentDepartmentId values are skipped by SUM; a group with only NULLs yields NULL, as in the source.",
    "FindProductsAtOrAboveLinkSum: EF Core translates Sum over an empty set as 0, which would keep products without links. An Any guard keeps only products with at least one link, so the comparison with the sum is NULL and excluded as in the source.",
    "Queries that return anonymous types return the non-generic IQueryable, as the rules show for projections. Row order is not specified by any source query (no outer ORDER BY), so rows are to be compared as multisets.",
    "FindCustomersByLabel and FindDisplayNames use LIKE and comparisons under the case-insensitive collation SQL_Latin1_General_CP1_CI_AS in both source and translation.",
    "ShopDepartment.ParentDepartmentId was insertable=false and updatable=false in Java. The C# property is a plain int?, and the Parent navigation is mapped with ForeignKey on ParentDepartmentId. The read-only restriction is not reproduced.",
    "The ShopOrders table has no input entity, so it is not mapped; the ShopOrderLines to ShopOrders foreign key is not modelled.",
    "Decimal columns carry the explicit SQL type decimal(18,4) and Sku carries varchar(32), so EF Core does not default to decimal(18,2) or nvarchar.",
    "Single-column keys that are not identity columns are marked DatabaseGenerated None; CustomerId is marked Identity. Composite keys use PrimaryKey with no Key attribute.",
    "The .jpql files carry no Java class name, so each query class is named after its file with a Query suffix (for example FindCustomerLabelsQuery), and its method takes the file's base name.",
    "The using System.Linq directive repeats the implicit using supplied by the caller; it is kept as in the example and is harmless."
  ]
}
```