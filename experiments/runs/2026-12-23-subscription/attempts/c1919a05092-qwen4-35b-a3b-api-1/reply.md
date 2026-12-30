FILE: ShopCustomer.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
    [MaxLength(32)]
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

FILE: FindProductLineDescriptionsRow.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;

namespace Shop;

// Result row of the query FindProductLineDescriptions. It is an entity type only because
// Entity Framework Core can materialise the result set of FromSqlRaw/SqlQueryRaw solely
// onto a type that is part of the model (there is no DTO projection and no [Keyless]
// attribute); it is never queried as a table, so it carries no [Table] annotation.
// The order of the properties is the order of the select list of the SQL statement.
public class FindProductLineDescriptionsRow
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}
```

FILE: FindAllocationNotesRow.cs | CSharpEntity

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// Result row of the query FindAllocationNotes. It is an entity type only because
// Entity Framework Core can materialise the result set of FromSqlRaw/SqlQueryRaw solely
// onto a type that is part of the model (there is no DTO projection and no [Keyless]
// attribute); it is never queried as a table, so it carries no [Table] annotation.
// The order of the properties is the order of the select list of the SQL statement.
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class FindAllocationNotesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindCustomerLabelsRow
{
    public int CustomerId { get; set; }

    public string Label { get; set; } = null!;
}

public static class FindCustomerLabels
{
    public static IQueryable<FindCustomerLabelsRow> FindCustomerLabels(DbContext ctx)
        => ctx.Set<ShopCustomer>()
              .Select(c => new FindCustomerLabelsRow
              {
                  CustomerId = c.CustomerId,
                  // concat(c.Name, ' (', c.Notes, ')') - the JPQL concat treats a null
                  // argument as the empty string, as T-SQL CONCAT does.
                  Label = c.Name + " (" + (c.Notes ?? "") + ")"
              });
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptions
{
    // The JPQL of this query uses the ordered set function listagg, which Entity Framework
    // Core cannot translate from LINQ; the statement is therefore executed as raw SQL.
    private const string Sql = @"
SELECT [p].[ProductId] AS [ProductId],
       [p].[ProductName] AS [ProductName],
       (SELECT STRING_AGG([ol].[Description], N'; ') WITHIN GROUP (ORDER BY [ol].[LineNumber])
          FROM [{{schema}}].[ShopOrderLines] AS [ol]
         WHERE [ol].[ProductId] = [p].[ProductId] AND [ol].[Quantity] > 2) AS [Descriptions]
  FROM [{{schema}}].[ShopProducts] AS [p]
 WHERE [p].[UnitPrice] > 20";

    public static IQueryable<FindProductLineDescriptionsRow> FindProductLineDescriptions(DbContext ctx)
        => ctx.Set<FindProductLineDescriptionsRow>()
              .AsNoTracking()
              .FromSqlRaw(Sql);
}
```

FILE: FindParentSumByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindParentSumByNameRow
{
    public string Name { get; set; } = null!;

    public int? ParentSum { get; set; }
}

public static class FindParentSumByName
{
    public static IQueryable<FindParentSumByNameRow> FindParentSumByName(DbContext ctx)
        => ctx.Set<ShopDepartment>()
              .GroupBy(d => d.Name)
              .Select(g => new FindParentSumByNameRow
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

public class FindCustomersByLabelRow
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;
}

public static class FindCustomersByLabel
{
    public static IQueryable<FindCustomersByLabelRow> FindCustomersByLabel(DbContext ctx)
        => ctx.Set<ShopCustomer>()
              .Where(c => (c.Name + " " + (c.Notes ?? "")).Contains("e"))
              .Select(c => new FindCustomersByLabelRow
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

public static class FindAllocationNotes
{
    // The JPQL of this query uses the ordered set function listagg, which Entity Framework
    // Core cannot translate from LINQ; the statement is therefore executed as raw SQL.
    private const string Sql = @"
SELECT [a].[CompanyId] AS [CompanyId],
       [a].[OrderId] AS [OrderId],
       [a].[LineNumber] AS [LineNumber],
       STRING_AGG([a].[Notes], N'; ') WITHIN GROUP (ORDER BY [a].[AllocationId]) AS [Notes]
  FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
 GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber]";

    public static IQueryable<FindAllocationNotesRow> FindAllocationNotes(DbContext ctx)
        => ctx.Set<FindAllocationNotesRow>()
              .AsNoTracking()
              .FromSqlRaw(Sql);
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindProductsAtOrAboveLinkSumRow
{
    public int ProductId { get; set; }
}

public static class FindProductsAtOrAboveLinkSum
{
    public static IQueryable<FindProductsAtOrAboveLinkSumRow> FindProductsAtOrAboveLinkSum(DbContext ctx)
        => ctx.Set<ShopProduct>()
              .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                                            .Where(l => l.FromProductId == p.ProductId)
                                            .Sum(l => l.LinkId))
              .Select(p => new FindProductsAtOrAboveLinkSumRow
              {
                  ProductId = p.ProductId
              });
}
```

FILE: FindDisplayNames.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindDisplayNamesRow
{
    public int CustomerId { get; set; }

    public string DisplayName { get; set; } = null!;
}

public static class FindDisplayNames
{
    public static IQueryable<FindDisplayNamesRow> FindDisplayNames(DbContext ctx)
        => ctx.Set<ShopCustomer>()
              .Select(c => new FindDisplayNamesRow
              {
                  CustomerId = c.CustomerId,
                  // coalesce(concat(c.Name, ' (', c.Notes, ')'), c.Name): the concat never
                  // yields null (Name is NOT NULL and a null Notes counts as ''), so the
                  // coalesce always takes its first argument and is inlined away.
                  DisplayName = c.Name + " (" + (c.Notes ?? "") + ")"
              });
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery

```sql
SELECT [p].[ProductId] AS [ProductId],
       [p].[ProductName] AS [ProductName],
       (SELECT STRING_AGG([ol].[Description], N'; ') WITHIN GROUP (ORDER BY [ol].[LineNumber])
          FROM [{{schema}}].[ShopOrderLines] AS [ol]
         WHERE [ol].[ProductId] = [p].[ProductId] AND [ol].[Quantity] > 2) AS [Descriptions]
  FROM [{{schema}}].[ShopProducts] AS [p]
 WHERE [p].[UnitPrice] > 20
```

FILE: FindAllocationNotes.sql | SqlQuery

```sql
SELECT [a].[CompanyId] AS [CompanyId],
       [a].[OrderId] AS [OrderId],
       [a].[LineNumber] AS [LineNumber],
       STRING_AGG([a].[Notes], N'; ') WITHIN GROUP (ORDER BY [a].[AllocationId]) AS [Notes]
  FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
 GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber]
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the interface did not report an exact version identifier",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "JPQL concat() null semantics: assumed Hibernate hands the arguments to the T-SQL CONCAT function, which treats a NULL argument as the empty string. Every nullable operand of a concat is therefore written as (x ?? \"\") so that the generated SQL (a + COALESCE(x, N'')) yields the same value as CONCAT. This decides FindCustomerLabels, FindCustomersByLabel and FindDisplayNames for customers whose Notes is NULL.",
    "Because of that choice, coalesce(concat(...), c.Name) in FindDisplayNames can never take its second argument (Name is NOT NULL, so the concat is never NULL); the coalesce is inlined away rather than written as a null-coalescing expression, which Entity Framework Core could not translate for a non-nullable left operand.",
    "listagg(x, sep) within group (order by y) has no Entity Framework Core LINQ translation, so FindProductLineDescriptions and FindAllocationNotes are written as raw SQL (FromSqlRaw) using T-SQL STRING_AGG(...) WITHIN GROUP (ORDER BY ...), the SQL Server 2022 equivalent of the Oracle-style LISTAGG. The SQL text appears both inline in the C# file (so the file compiles and runs on its own) and in the matching .sql file.",
    "Entity Framework Core can materialise a raw SQL result set only onto a type that is part of the model, and there is no [Keyless] annotation. Two extra entity classes, FindProductLineDescriptionsRow and FindAllocationNotesRow, were therefore added as entity files; they are never queried as tables and so carry no [Table] annotation, but they do need keys (ProductId; the composite CompanyId/OrderId/LineNumber) because queries track entities. Their property declaration order equals the SELECT list order, since Entity Framework Core binds raw result columns to entity properties by position; the column aliases also match the property names.",
    "AsNoTracking() is applied to those two raw SQL queries only, so that enumerating a query twice cannot raise a duplicate-tracking error; it does not change the returned rows.",
    "The JPA @IdClass nested classes (ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) were dropped: Entity Framework Core has no id-class concept and the composite keys are declared with [PrimaryKey]. Keeping them as public nested classes would have made the caller register them as entity types.",
    "@Column(insertable = false, updatable = false) on ShopDepartment.ParentDepartmentId has no Entity Framework Core annotation; the property is mapped as the FK property of the self-referencing parent navigation with [ForeignKey(nameof(ParentDepartmentId))], which keeps the column mapped exactly once. Navigation names keep the Java spelling (parent).",
    "Java types were mapped as: Integer -> int (or int? where the column is nullable), BigDecimal -> decimal, boolean -> bool, String -> string / string?. [Required] was applied only to String columns that are NOT NULL; [MaxLength] mirrors the declared lengths.",
    "HQL sum() over an Integer column yields a Long in Java; the EF translation of g.Sum(x => x.ParentDepartmentId) yields int?. It is assumed the caller compares the values numerically rather than by CLR type.",
    "No ORDER BY was added anywhere: the JPQL sources have none, so row order is whatever the database returns.",
    "Naming: each query file holds one public static class named after the .jpql file and one public static method of the same name taking DbContext ctx; the projection classes are named <Query>Row with members named exactly after the JPQL select-list aliases, and are public classes of query files, which the caller does not register as entity types."
  ]
}
```