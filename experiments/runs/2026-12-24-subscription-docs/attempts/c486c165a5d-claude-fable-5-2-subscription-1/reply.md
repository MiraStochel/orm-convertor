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
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Notes == null ? (string?)null : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    private const string Sql = """
        SELECT p.[ProductId] AS [ProductId],
               p.[ProductName] AS [ProductName],
               (SELECT STRING_AGG(CAST(ol.[Description] AS varchar(max)), '; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[UnitPrice] > 20
        """;

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindProductLineDescriptionsRow>(Sql);
    }
}

internal sealed class FindProductLineDescriptionsRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(CAST(ol.[Description] AS varchar(max)), '; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20
```

FILE: FindParentSumByName.cs | CSharpQuery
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

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    private const string Sql = """
        SELECT a.[CompanyId] AS [CompanyId],
               a.[OrderId] AS [OrderId],
               a.[LineNumber] AS [LineNumber],
               STRING_AGG(CAST(a.[Notes] AS varchar(max)), '; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
        FROM [{{schema}}].[ShopOrderLineAllocations] AS a
        GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
        """;

    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindAllocationNotesRow>(Sql);
    }
}

internal sealed class FindAllocationNotesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.[CompanyId] AS [CompanyId],
       a.[OrderId] AS [OrderId],
       a.[LineNumber] AS [LineNumber],
       STRING_AGG(CAST(a.[Notes] AS varchar(max)), '; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        var links = ctx.Set<ShopProductLink>();

        return ctx.Set<ShopProduct>()
            .Where(p => links.Any(l => l.FromProductId == p.ProductId)
                && p.ProductId >= links.Where(l => l.FromProductId == p.ProductId).Sum(l => l.LinkId))
            .Select(p => new
            {
                ProductId = p.ProductId
            });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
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
                DisplayName = c.Notes == null ? c.Name : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached account context block holding the user's e-mail address: ignored, not used in the translation and not reproduced here.",
    "System-supplied environment information (working directory, platform, shell, OS version, current date, model name): ignored, apart from the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 7 and EF Core 10 and is untested.",
    "Hibernate's SQL Server dialect renders JPQL concat() with the T-SQL + operator, so with CONCAT_NULL_YIELDS_NULL on a NULL argument makes the whole result NULL. FindCustomerLabels therefore returns a NULL Label when Notes is NULL, FindCustomersByLabel excludes customers whose Notes is NULL, and FindDisplayNames falls back to Name when Notes is NULL. The LINQ queries state these NULL rules explicitly, so they hold whether or not EF Core wraps nullable concatenation operands in COALESCE.",
    "Hibernate's SQL Server dialect renders listagg(x, sep) within group (order by ...) as string_agg(cast(x as varchar(max)), sep) within group (order by ...). The two listagg queries are therefore written as raw SQL through SqlQueryRaw with the same cast to varchar(max). Under the database collation that cast maps characters outside code page 1252 to best-fit characters or '?'; if Hibernate does not emit the cast, rows with such characters would differ.",
    "The ordered string aggregation was not written in LINQ, because the supplied documentation lists the ordered STRING_AGG translation as EF Core 11.0 and because string.Join treats NULL elements and empty groups differently from STRING_AGG.",
    "The raw SQL queries materialise into internal result classes declared in the query files (FindProductLineDescriptionsRow, FindAllocationNotesRow). They are unmapped ad hoc types for SqlQueryRaw, their public properties carry the alias names, and they are internal so that they cannot be registered as entity types.",
    "SQL SUM over no rows or only NULLs is NULL in Hibernate, while EF Core's Sum translates to COALESCE(SUM(...), 0). FindParentSumByName therefore returns NULL when a group has no non-NULL ParentDepartmentId, and FindProductsAtOrAboveLinkSum adds an Any() check so that products without links are excluded as in the source.",
    "ParentSum is returned as long? because Hibernate types sum over an Integer attribute as Long. The cast is applied outside the SUM, so the aggregation itself stays an int SUM as in the source.",
    "The single-column query FindProductsAtOrAboveLinkSum returns objects with one member named ProductId rather than bare values.",
    "Each query file holds a public static class named <QueryName>Query with one public static method named after the query, because a C# member cannot have the name of its enclosing type.",
    "The JPA @IdClass classes OrderLineId and OrderLineAllocationId were not translated: EF Core expresses the composite keys with [PrimaryKey] and needs no id class, and a public nested class could be registered as an entity type.",
    "Integer attributes over NOT NULL columns are mapped as non-nullable int; ParentDepartmentId is int?. The navigation ShopDepartment.parent is kept with its source name and mapped to ParentDepartmentId through [ForeignKey]. No other navigation is declared, so conventions discover no further relationship.",
    "No source query has an ORDER BY, so row order is undefined in both the source and the translation. The order of tied elements inside a string aggregation (for example equal LineNumber values from different orders) is undefined in both as well.",
    "The placeholder {{schema}} is written literally in the [Table] attributes and SQL texts and is assumed to be replaced by a schema name without curly braces before compilation."
  ]
}
```