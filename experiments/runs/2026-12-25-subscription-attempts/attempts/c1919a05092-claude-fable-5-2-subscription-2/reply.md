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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    public sealed class Row
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public string? Descriptions { get; set; }
    }

    private const string Sql = @"SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(CAST(ol.[Description] AS varchar(max)), '; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20";

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
    }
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
    public sealed class Row
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public string? Notes { get; set; }
    }

    private const string Sql = @"SELECT a.[CompanyId] AS [CompanyId],
       a.[OrderId] AS [OrderId],
       a.[LineNumber] AS [LineNumber],
       STRING_AGG(CAST(a.[Notes] AS varchar(max)), '; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]";

    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
    }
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
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not used or repeated anywhere in the translation.",
    "The interface supplied a system prompt with an environment description (working directory, platform, shell, OS version, current date, model identity, general safety notes on downloaded files); apart from the model identity reported above it was ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on recalled behaviour of Hibernate ORM 7.4.5 and EF Core 10.",
    "Hibernate's SQL Server dialect renders HQL concat(...) with the T-SQL + operator, so a NULL argument makes the whole result NULL (CONCAT_NULL_YIELDS_NULL is on). FindCustomerLabels therefore returns a NULL Label when Notes is NULL, FindCustomersByLabel excludes customers whose Notes is NULL, and FindDisplayNames falls back to Name when Notes is NULL. The LINQ queries state this NULL handling explicitly with a conditional or a null check, so they do not depend on how EF Core translates string concatenation.",
    "Hibernate's SQL Server dialect renders listagg(x, sep) within group (order by ...) as string_agg(cast(x as varchar(max)), sep) within group (order by ...). NULL elements are skipped and the result is NULL when there is no non-NULL element. EF Core's string.Join translation would turn NULL elements and empty results into empty strings, so both listagg queries are written as raw SQL through SqlQueryRaw.",
    "The cast to varchar(max) inside string_agg is reproduced because I recall Hibernate emitting it for every argument, but I am not certain of that. Under collation SQL_Latin1_General_CP1_CI_AS it turns characters outside code page 1252 into best-fit characters or '?'. If Hibernate does not emit the cast, results differ only for such characters.",
    "The ordering inside STRING_AGG is kept exactly as in the source. In FindProductLineDescriptions it orders by LineNumber only, so lines of different orders with the same LineNumber have no defined relative order in either the source or the translation.",
    "SQL SUM returns NULL for an empty set or a group of only NULLs, whereas EF Core wraps SUM in COALESCE(..., 0). FindParentSumByName therefore returns NULL through a MAX(...) IS NULL check, and FindProductsAtOrAboveLinkSum adds an EXISTS check so that products without links are excluded, as the comparison with NULL excludes them in the source.",
    "ParentSum is returned as long? because Hibernate types the sum of an Integer attribute as Long. The SUM itself is still computed over int on the server, as in the source, and only its result is converted.",
    "None of the queries has an ORDER BY, so the order of the returned rows is undefined in both source and translation; the caller is assumed to compare rows without regard to order.",
    "FindParentSumByName groups on the server under the case-insensitive column collation, as the source does. Which spelling of Name represents a group of names that differ only in case or trailing spaces is chosen by SQL Server in both cases.",
    "Each query file holds one public static class named <QueryName>Query with one public static method named exactly after the query, because C# forbids a member with the name of its enclosing type. All methods return the non-generic IQueryable.",
    "The result classes of the two raw SQL queries are public nested classes named Row inside the static query class, with properties named after the select-list aliases. They are not entity types and are mapped ad hoc by SqlQueryRaw.",
    "The raw SQL text contains no braces once {{schema}} has been replaced, so it is safe as the format string of SqlQueryRaw; it has no trailing semicolon and no top-level ORDER BY, so it stays composable.",
    "The Java IdClass types OrderLineId and OrderLineAllocationId are not translated to classes: EF Core expresses the composite keys with [PrimaryKey], and a public nested class in an entity file would be registered as an entity type by the caller.",
    "Only the six entity classes of the input are translated; no entity is added for the table ShopOrders, because the input has none.",
    "Java Integer and int map to int (int? for the nullable ParentDepartmentId), BigDecimal to decimal with column type decimal(18,4), boolean to bool, String to string. Sku is mapped as varchar(32), the other strings as nvarchar with the lengths of the table definition.",
    "Keys that are not IDENTITY columns are marked DatabaseGeneratedOption.None; ShopCustomer.CustomerId is marked Identity.",
    "ShopDepartment.parent keeps its lower-case name and is mapped as an optional self-referencing many-to-one navigation over ParentDepartmentId through [ForeignKey]; no inverse collection is added and no query uses it.",
    "The literal comparisons (UnitPrice > 20, Quantity > 2, LIKE '%e%') are evaluated on the server under the column collations in both source and translation."
  ]
}
```