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

public static class FindCustomerLabels
{
    public static IQueryable<object> FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + (c.Notes ?? "") + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class FindProductLineDescriptionsRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}

public static class FindProductLineDescriptions
{
    private const string Sql = """
        SELECT [p].[ProductId] AS [ProductId], [p].[ProductName] AS [ProductName],
               (SELECT STRING_AGG([ol].[Description], '; ') WITHIN GROUP (ORDER BY [ol].[LineNumber])
                  FROM [{{schema}}].[ShopOrderLines] AS [ol]
                 WHERE [ol].[ProductId] = [p].[ProductId] AND [ol].[Quantity] > 2) AS [Descriptions]
          FROM [{{schema}}].[ShopProducts] AS [p]
         WHERE [p].[UnitPrice] > 20
        """;

    public static IQueryable<FindProductLineDescriptionsRow> FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindProductLineDescriptionsRow>(Sql);
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery

```sql
SELECT [p].[ProductId] AS [ProductId], [p].[ProductName] AS [ProductName],
       (SELECT STRING_AGG([ol].[Description], '; ') WITHIN GROUP (ORDER BY [ol].[LineNumber])
          FROM [{{schema}}].[ShopOrderLines] AS [ol]
         WHERE [ol].[ProductId] = [p].[ProductId] AND [ol].[Quantity] > 2) AS [Descriptions]
  FROM [{{schema}}].[ShopProducts] AS [p]
 WHERE p.UnitPrice > 20
```

FILE: FindParentSumByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByName
{
    public static IQueryable<object> FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(d => d.ParentDepartmentId)
            });
    }
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabel
{
    public static IQueryable<object> FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => EF.Functions.Like(c.Name + " " + (c.Notes ?? ""), "%e%"))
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

public sealed class FindAllocationNotesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}

public static class FindAllocationNotes
{
    private const string Sql = """
        SELECT [a].[CompanyId] AS [CompanyId], [a].[OrderId] AS [OrderId], [a].[LineNumber] AS [LineNumber],
               STRING_AGG([a].[Notes], '; ') WITHIN GROUP (ORDER BY [a].[AllocationId]) AS [Notes]
          FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
         GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber]
        """;

    public static IQueryable<FindAllocationNotesRow> FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindAllocationNotesRow>(Sql);
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery

```sql
SELECT [a].[CompanyId] AS [CompanyId], [a].[OrderId] AS [OrderId], [a].[LineNumber] AS [LineNumber],
       STRING_AGG([a].[Notes], '; ') WITHIN GROUP (ORDER BY [a].[AllocationId]) AS [Notes]
  FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
 GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSum
{
    public static IQueryable<object> FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        return ctx.Set<ShopProductLink>()
            .GroupBy(l => l.FromProductId)
            .Select(g => new
            {
                FromProductId = g.Key,
                LinkSum = g.Sum(l2 => l2.LinkId)
            })
            .Where(x => x.FromProductId >= x.LinkSum)
            .Select(x => new
            {
                ProductId = x.FromProductId
            });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNames
{
    public static IQueryable<object> FindDisplayNames(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = (c.Name + " (" + (c.Notes ?? "") + ")") ?? c.Name
            });
    }
}
```

REPORT:

```json
{
  "model": "The assistant model behind this interface (an Anthropic Claude model). No explicit model version string was supplied in this conversation, so none is named here.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "I did not search the web, open any link or repository, run code, or read or write any file; I used no tool at all and no context beyond this message (no memory, saved facts, custom instructions, project or attached file).",
    "JPQL 'concat' semantics (the single biggest judgement call): I assumed Hibernate 7 renders the JPQL concat function on SQL Server as the T-SQL CONCAT() function, which treats a NULL argument as an empty string. It is therefore translated as C# string '+' with '?? \"\"' around the nullable arguments (ShopCustomer.Name is NOT NULL, so only Notes needs it): FindCustomerLabels -> Name + ' (' + COALESCE(Notes,'') + ')'; FindCustomersByLabel -> LIKE '%e%' on Name + ' ' + COALESCE(Notes,''); FindDisplayNames -> the same expression wrapped in COALESCE(..., Name). If Hibernate instead emitted the NULL-propagating '||'/'+' form, the '?? \"\"' terms would have to be removed. Reason for the choice: SQL Server and MySQL have no '||' concatenation operator, so Hibernate must generate dialect-specific SQL, and SQL Server's own CONCAT() is the natural rendering; also the JPQL uses a 4-argument concat, which only maps onto a variadic SQL function.",
    "JPA @IdClass nested classes (ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are omitted: Entity Framework Core expresses the composite key with [PrimaryKey(...)] of Microsoft.EntityFrameworkCore on the entity itself. A second public class in an entity file would be registered by the caller as an extra entity type.",
    "ShopDepartment.parent is kept as a navigation but its foreign key is named explicitly with [ForeignKey(nameof(ParentDepartmentId))] so that EF Core reuses the existing scalar column instead of creating a shadow key. The JPA 'insertable = false, updatable = false' on the scalar column has no data-annotation equivalent in EF Core and is irrelevant for the read-only queries here.",
    "Java types were mapped as: Integer -> int (int? where the column is nullable), BigDecimal -> decimal, boolean -> bool, String -> string (string? where nullable). All Java fields became public auto-properties, as EF Core requires.",
    "Column types follow the DDL: [MaxLength] for the nvarchar columns, TypeName = \"decimal(18,4)\" for the two UnitPrice columns and TypeName = \"varchar(32)\" for ShopProduct.Sku. No schema is created or validated.",
    "'listagg(...) within group (order by ...)' has no EF Core LINQ equivalent, so FindProductLineDescriptions and FindAllocationNotes are written as T-SQL with STRING_AGG(...) WITHIN GROUP (ORDER BY ...) and executed through ctx.Database.SqlQueryRaw<T>(...) instead of ctx.Set<TEntity>() (the rules explicitly allow SqlQueryRaw). Their SQL text is also delivered as the two .sql files and is embedded verbatim in the query files.",
    "The row types of the two raw-SQL queries (FindProductLineDescriptionsRow, FindAllocationNotesRow) are public classes declared in the query files, with property names and column aliases identical to the JPQL select-list aliases, so EF Core can shape the result set. Public classes in query files are not registered as entity types.",
    "Projections of the pure-LINQ queries are anonymous types and the methods are declared as returning IQueryable<object> (IQueryable<T> is covariant), so the caller enumerates anonymous objects whose members carry the source aliases.",
    "FindProductsAtOrAboveLinkSum is rewritten as GROUP BY FromProductId / SUM(LinkId) / HAVING FromProductId >= SUM over ShopProductLinks. This returns the same rows as the correlated-subquery form: a product with no links has a NULL sum in SQL (row excluded), and here it has no group (row absent); FK_ShopProductLinks_From guarantees every FromProductId exists in ShopProducts, so selecting the product id from the link table yields the same set as selecting from ShopProducts.",
    "sum(d.ParentDepartmentId) keeps the nullable CLR type so EF Core emits SUM() and NULL for groups where every value is NULL, exactly as the JPQL/SQL does.",
    "No ORDER BY was added anywhere, because none of the source queries has one; row order is therefore left to the database, as in the source.",
    "Queries are written without WithNoTracking() or any other configuration change; the caller's context settings (tracking, default compatibility level, UTC/invariant culture) are left untouched.",
    "The {{schema}} placeholder is written literally in every [Table(...Schema = ...)] annotation and in every SQL text; it is replaced with the real schema before compilation."
  ]
}
```