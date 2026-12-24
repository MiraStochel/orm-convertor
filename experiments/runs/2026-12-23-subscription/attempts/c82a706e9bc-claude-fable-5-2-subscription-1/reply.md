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
                Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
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
    private const string Sql =
        @"SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(ol.[Description], '; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20";

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindProductLineDescriptionsRow>(Sql);
    }

    [Keyless]
    public class FindProductLineDescriptionsRow
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public string? Descriptions { get; set; }
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(ol.[Description], '; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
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
                    ? null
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
            .Select(c => new { CustomerId = c.CustomerId, Name = c.Name });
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
    private const string Sql =
        @"SELECT a.[CompanyId] AS [CompanyId], a.[OrderId] AS [OrderId], a.[LineNumber] AS [LineNumber],
       STRING_AGG(a.[Notes], '; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]";

    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindAllocationNotesRow>(Sql);
    }

    [Keyless]
    public class FindAllocationNotesRow
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public string? Notes { get; set; }
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.[CompanyId] AS [CompanyId], a.[OrderId] AS [OrderId], a.[LineNumber] AS [LineNumber],
       STRING_AGG(a.[Notes], '; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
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
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        return ctx.Set<ShopProduct>()
            .Where(p => links.Any(l => l.FromProductId == p.ProductId)
                && p.ProductId >= links.Where(l => l.FromProductId == p.ProductId).Sum(l => l.LinkId))
            .Select(p => new { ProductId = p.ProductId });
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface with account context (the user's email address). Ignored; the address is not reproduced here.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name). Ignored, except that the model name fills the \"model\" field of this report.",
    "The interface's agent-identity instructions (Claude Agent SDK). Not used for the translation."
  ],
  "assumptions": [
    "No tool was used and nothing was searched, opened, run, read or written; the translation comes from this message and prior knowledge only, and none of it was compiled or run.",
    "Hibernate's SQL Server dialect renders HQL concat() with the + operator, so a NULL argument makes the whole result NULL. The three concat queries therefore make the NULL case explicit: Label is NULL when Notes is NULL, DisplayName falls back to Name, and FindCustomersByLabel drops rows whose Notes is NULL. This gives the same rows whether or not EF Core coalesces nullable operands of a string concatenation.",
    "Hibernate's sum() returns NULL over no rows or only NULLs, while EF Core's Sum is rendered as COALESCE(SUM(...), 0). FindParentSumByName therefore returns NULL when MAX(ParentDepartmentId) of the group is NULL, and FindProductsAtOrAboveLinkSum adds an EXISTS test so that products without links are left out, as the comparison with NULL does in the source.",
    "ParentSum is returned as long? because Hibernate types sum() over an Integer as Long. The SUM itself still runs over int, as in the source, and is cast afterwards.",
    "Hibernate renders listagg(...) within group (...) on SQL Server 2022 as string_agg(arg, '; ') within group (order by ...), without casting a string-typed argument to varchar(max). STRING_AGG skips NULLs and returns NULL for an empty or all-NULL set. If Hibernate does cast the argument to varchar(max), results differ only for characters outside code page 1252 and for aggregates over 8000 bytes.",
    "EF Core's string.Join translation coalesces NULL elements and the NULL result to an empty string, so the two listagg queries are written as SQL through SqlQueryRaw, with the same statements added as .sql files.",
    "The row types of the two SqlQueryRaw queries are public classes nested in their query class, so each query file still has one top-level public static class. They are marked [Keyless] so they stay harmless if they are registered as entity types anyway. Their property names are the aliases of the source select list.",
    "A query class cannot have a method with its own name, so each class is named <QueryName>Query, its method <QueryName> and its file <QueryName>.cs, after the .jpql file.",
    "All query methods declare the non-generic IQueryable return type, because every query returns a projection.",
    "ShopDepartment.parent keeps its lower-case name and is mapped with [ForeignKey(nameof(ParentDepartmentId))] as an optional self-reference without an inverse navigation. No other navigation is added, because the input has none.",
    "The table ShopOrders has no entity class in the input and is therefore not mapped.",
    "Keys that the database does not generate (ProductId, DepartmentId, LinkId) are marked DatabaseGeneratedOption.None, and CustomerId is marked Identity. Java Integer key and column fields over NOT NULL columns are mapped as int; ParentDepartmentId is int?.",
    "Non-nullable string properties are initialised with null! to avoid nullable-reference warnings; this does not change the mapping.",
    "Where the source leaves row order or the order of ties inside STRING_AGG undefined, the translation leaves it undefined too. The name returned for a GROUP BY d.Name group under the case-insensitive collation is whichever one SQL Server picks, as in the source."
  ]
}
```