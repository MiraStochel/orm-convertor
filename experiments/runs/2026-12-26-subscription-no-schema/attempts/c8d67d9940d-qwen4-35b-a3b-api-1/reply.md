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
    [Column("Name")]
    public string Name { get; set; } = null!;

    [Column("Notes")]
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
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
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

    [Column("Notes")]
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
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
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
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    [Required]
    [Column("Name")]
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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Required]
    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Required]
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
    // JPQL concat(c.Name, ' (', c.Notes, ')') is rendered by Hibernate as the
    // SQL concat() function of SQL Server, which treats a NULL argument as an
    // empty string.  Name is NOT NULL, so the equivalent expression in LINQ is
    // a plain concatenation with the nullable argument coalesced to ''.
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + (c.Notes ?? "") + ")"
            });
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    // The source query aggregates with listagg(...) within group (order by ...).
    // EF Core has no operator that translates to STRING_AGG, so the ordered,
    // NULL-skipping aggregation (NULL when a product has no qualifying line) is
    // reproduced here while keeping the whole query lazy: Rows is an iterator,
    // so nothing is executed until the returned IQueryable is enumerated, and
    // both SELECT statements complete one after the other.
    public static IQueryable FindProductLineDescriptions(DbContext ctx) =>
        Rows(ctx).AsQueryable();

    private static IEnumerable<object> Rows(DbContext ctx)
    {
        var products = ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 20)
            .Select(p => new { p.ProductId, p.ProductName })
            .ToList();

        var grouped = ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity > 2)
            .OrderBy(ol => ol.LineNumber)
            .ToList()
            .GroupBy(ol => ol.ProductId)
            .ToDictionary(g => g.Key, g => Listagg(g));

        foreach (var product in products)
        {
            yield return new
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Descriptions = grouped.TryGetValue(product.ProductId, out var descriptions)
                    ? descriptions
                    : null
            };
        }
    }

    private static string? Listagg(IEnumerable<ShopOrderLine> lines)
    {
        var values = new List<string>();

        foreach (var line in lines)
        {
            if (line.Description != null)
            {
                values.Add(line.Description);
            }
        }

        return values.Count == 0 ? null : string.Join("; ", values);
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx) =>
        ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(x => x.ParentDepartmentId)
            });
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    // concat(c.Name, ' ', c.Notes) like '%e%'
    public static IQueryable FindCustomersByLabel(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Where(c => (c.Name + " " + (c.Notes ?? "")).Contains("e"))
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Name = c.Name
            });
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    // listagg(a.Notes, '; ') within group (order by a.AllocationId asc)
    // has no EF Core translation (SQL Server spells it
    // STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId)), so the
    // aggregation - ordered, skipping NULL notes, NULL when a group holds no
    // note at all - is done here.  The EF query itself stays lazy: the
    // enumerable of allocations is only read when the result is enumerated.
    public static IQueryable FindAllocationNotes(DbContext ctx) =>
        ctx.Set<ShopOrderLineAllocation>()
            .AsEnumerable()
            .GroupBy(a => new { a.CompanyId, a.OrderId, a.LineNumber })
            .Select(g => new
            {
                CompanyId = g.Key.CompanyId,
                OrderId = g.Key.OrderId,
                LineNumber = g.Key.LineNumber,
                Notes = Listagg(g)
            })
            .AsQueryable();

    private static string? Listagg(IEnumerable<ShopOrderLineAllocation> allocations)
    {
        var values = new List<string?>();

        foreach (var allocation in allocations.OrderBy(x => x.AllocationId))
        {
            if (allocation.Notes != null)
            {
                values.Add(allocation.Notes);
            }
        }

        return values.Count == 0 ? null : string.Join("; ", values);
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    // The sum is nullable so that a product without links compares against NULL
    // (and is therefore not selected), exactly as the JPQL subquery does.
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx) =>
        ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (int?)l.LinkId))
            .Select(p => new
            {
                ProductId = p.ProductId
            });
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = (c.Name + " (" + (c.Notes ?? "") + ")") ?? c.Name
            });
}
```

REPORT:

```json
{
  "model": "Qwen3.7-Max",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "{{schema}} is written as the schema of every table, in the [Table] attributes; no .sql file is supplied because no query uses FromSqlRaw/SqlQueryRaw.",
    "Private JPA fields became public auto-properties (EF Core needs accessible members). Java Integer on a key or a NOT NULL column became int, the nullable one (ShopDepartment.ParentDepartmentId) became int?, primitive int/boolean became int/bool, BigDecimal became decimal; decimal precision is left at EF Core's default because the real column precision is unknown and it does not change the returned rows.",
    "ShopOrderLine and ShopOrderLineAllocation use [PrimaryKey] with the column names of the JPA @IdClass; the nested Id classes have no EF counterpart.",
    "ShopDepartment.parent shares the ParentDepartmentId column with the scalar property, as in the JPA mapping. EF Core has no attribute for insertable/updatable = false, so the column is readable and writable there; no query writes it. The navigation is declared with [ForeignKey(nameof(ParentDepartmentId))] so that no shadow foreign-key property is created.",
    "Hibernate's JPQL concat(a, b, c) is assumed to be rendered by Hibernate on SQL Server as the SQL concat() function, which turns NULL arguments into empty strings. Because ShopCustomer.Name is NOT NULL, the LINQ form Name + \" (\" + (Notes ?? \"\") + \")\" (plus ISNULL/COALESCE on Notes) yields exactly the same values; the same reasoning applies to FindCustomersByLabel. This is a judgement call: if Hibernate instead rendered a NULL-propagating concatenation, the three queries that touch Notes would differ for rows with NULL notes.",
    "coalesce(x, y) is written as x ?? y, keeping the JPQL shape even though, under the concat reading above, the fallback can never fire.",
    "listagg(expr, sep) within group (order by ...) has no EF Core LINQ translation (SQL Server spells it STRING_AGG(expr, sep) WITHIN GROUP (ORDER BY ...)), and raw SQL was avoided so that every file compiles without a provider-specific API whose exact shape could not be verified. FindProductLineDescriptions and FindAllocationNotes therefore aggregate on the client, reproducing STRING_AGG semantics: ordered by LineNumber/AllocationId ascending, NULL values skipped, NULL result when a product/group has no value. Both methods stay lazy (Rows is an iterator; the allocation enumerable is read only on enumeration), and the two SELECT statements in FindProductLineDescriptions complete one after the other so that no data reader is open while the second query runs.",
    "Hibernate's sum() over an integer column returns a Java Long, while the EF projections return int?/int; the caller is assumed to compare numbers numerically rather than by CLR type.",
    "Every query returns an anonymous type whose members carry the JPQL alias names, including the single-column query FindProductsAtOrAboveLinkSum; rows are expected in the same natural order as the source query (table scan for the non-aggregated queries, GROUP BY order for the aggregated ones).",
    "Query methods are named exactly as the source queries and take only the DbContext; the enclosing static classes carry a Query suffix so that no member is declared with the same name as its enclosing type (which the C# compiler rejects). The namespace is Shop, as in the input.",
    "ShopCustomer.CustomerId is mapped as a store-generated identity column, as in the source."
  ]
}
```