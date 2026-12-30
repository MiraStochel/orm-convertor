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

FILE: FindProductLineDescriptionsRow.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;

namespace Shop;

// Result row of the query FindProductLineDescriptions. It is an entity type only because
// Entity Framework Core can materialise the result set of FromSqlRaw solely onto a type
// that is part of the model (there is no DTO projection and no [Keyless] attribute); it is
// never queried as a table, so it carries no [Table] annotation. The property declaration
// order is the order of the select list of the SQL statement and every property name
// equals the alias of the matching select-list item.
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
// Entity Framework Core can materialise the result set of FromSqlRaw solely onto a type
// that is part of the model (there is no DTO projection and no [Keyless] attribute); it is
// never queried as a table, so it carries no [Table] annotation. The property declaration
// order is the order of the select list of the SQL statement and every property name
// equals the alias of the matching select-list item.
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

public static class FindCustomerLabelsQuery
{
    // The class carries the suffix Query because C# forbids a member whose name is the
    // name of its enclosing type; the method keeps the name of the source query.
    public static IQueryable<FindCustomerLabelsRow> FindCustomerLabels(DbContext ctx)
        => ctx.Set<ShopCustomer>()
              .Select(c => new FindCustomerLabelsRow
              {
                  CustomerId = c.CustomerId,
                  // concat(c.Name, ' (', c.Notes, ')') - the JPQL concat is rendered to the
                  // T-SQL concat function, which treats a NULL argument as the empty string,
                  // so the nullable argument is wrapped in a null-coalescing expression.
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
    // The class carries the suffix Query because C# forbids a member whose name is the
    // name of its enclosing type; the method keeps the name of the source query.
    // The JPQL of this query uses the ordered set function listagg, which Entity Framework
    // Core cannot translate from LINQ; the statement is therefore executed as raw SQL. The
    // type argument of FromSqlRaw is given explicitly.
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
              .FromSqlRaw<FindProductLineDescriptionsRow>(Sql);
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

public static class FindParentSumByNameQuery
{
    // The class carries the suffix Query because C# forbids a member whose name is the
    // name of its enclosing type; the method keeps the name of the source query.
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

public static class FindCustomersByLabelQuery
{
    // The class carries the suffix Query because C# forbids a member whose name is the
    // name of its enclosing type; the method keeps the name of the source query.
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

public static class FindAllocationNotesQuery
{
    // The class carries the suffix Query because C# forbids a member whose name is the
    // name of its enclosing type; the method keeps the name of the source query.
    // The JPQL of this query uses the ordered set function listagg, which Entity Framework
    // Core cannot translate from LINQ; the statement is therefore executed as raw SQL. The
    // type argument of FromSqlRaw is given explicitly.
    private const string Sql = @"
SELECT [a].[CompanyId] AS [CompanyId],
       [a].[OrderId] AS [OrderId],
       [a].[LineNumber] AS [LineNumber],
       STRING_AGG([a].[Notes], N'; ') WITHIN GROUP (ORDER BY [a].[AllocationId]) AS [Notes]
  FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
 GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber]";

    public static IQueryable<FindAllocationNotesRow> FindAllocationNotes(DbContext ctx)
        => ctx.Set<FindAllocationNotesRow>()
              .FromSqlRaw<FindAllocationNotesRow>(Sql);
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

public static class FindProductsAtOrAboveLinkSumQuery
{
    // The class carries the suffix Query because C# forbids a member whose name is the
    // name of its enclosing type; the method keeps the name of the source query. A product
    // without links has a NULL sum, and the comparison with NULL is unknown, so the row is
    // left out - as in the source query.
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

public static class FindDisplayNamesQuery
{
    // The class carries the suffix Query because C# forbids a member whose name is the
    // name of its enclosing type; the method keeps the name of the source query.
    public static IQueryable<FindDisplayNamesRow> FindDisplayNames(DbContext ctx)
        => ctx.Set<ShopCustomer>()
              .Select(c => new FindDisplayNamesRow
              {
                  CustomerId = c.CustomerId,
                  // coalesce(concat(c.Name, ' (', c.Notes, ')'), c.Name): the concat never
                  // yields NULL (Name is NOT NULL and a NULL Notes counts as ''), so the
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
    "C# forbids a member whose name is the name of its enclosing type (CS0542), so the static class around each query method carries the suffix Query (FindCustomerLabelsQuery, ...). The method keeps the exact name of the source query, as the answer form fixes only the method name and leaves the class name open; the projection classes keep the names <Query>Row.",
    "FromSqlRaw is called with an explicit type argument (FromSqlRaw<FindProductLineDescriptionsRow>(Sql), FromSqlRaw<FindAllocationNotesRow>(Sql)) so that no type inference over the receiver is needed, and the AsNoTracking() call that preceded it was dropped: the raw result sets have unique keys (one row per ProductId; one row per CompanyId/OrderId/LineNumber group), so tracking cannot raise a duplicate-key error.",
    "Every entity class now carries [Table(\"...\", Schema = \"{{schema}}\")]: ShopCustomer, ShopProduct and ShopProductLink had been left to the naming conventions before, which would have put them in the default schema dbo instead of {{schema}}.",
    "JPQL concat() null semantics: assumed Hibernate renders the JPQL concat as the T-SQL concat function, which treats a NULL argument as the empty string. Every nullable operand of a concat is therefore written as (x ?? \"\"), so the generated SQL (a + COALESCE(x, N'')) yields the same value as concat. This decides FindCustomerLabels, FindCustomersByLabel and FindDisplayNames for customers whose Notes is NULL.",
    "Because of that choice, coalesce(concat(...), c.Name) in FindDisplayNames can never take its second argument (Name is NOT NULL, so the concat is never NULL); the coalesce is inlined away rather than written as a null-coalescing expression over a non-nullable left operand.",
    "listagg(x, sep) within group (order by y) has no Entity Framework Core LINQ translation, so FindProductLineDescriptions and FindAllocationNotes are written as raw SQL (FromSqlRaw) using T-SQL STRING_AGG(...) WITHIN GROUP (ORDER BY ...), the SQL Server equivalent of the Oracle-style LISTAGG, including its NULL result for an empty set and its ignoring of NULL values. The SQL text appears both inline in the C# file (so the file compiles and runs on its own) and in the matching .sql file.",
    "Entity Framework Core can materialise a raw SQL result set only onto a type that is part of the model, and there is no [Keyless] annotation. Two extra entity classes, FindProductLineDescriptionsRow and FindAllocationNotesRow, were therefore added as entity files; they are never queried as tables, so they carry no [Table] annotation, but they do need keys (ProductId; the composite CompanyId/OrderId/LineNumber) because queries track entities. Their property declaration order equals the SELECT list order and every property name equals the alias of the matching select-list item.",
    "The JPA @IdClass nested classes (ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) were dropped: Entity Framework Core has no id-class concept and the composite keys are declared with [PrimaryKey]. Keeping them as public nested classes would have made the caller register them as entity types.",
    "@Column(insertable = false, updatable = false) on ShopDepartment.ParentDepartmentId has no Entity Framework Core annotation; the property is mapped as the FK property of the self-referencing parent navigation with [ForeignKey(nameof(ParentDepartmentId))], which keeps the column mapped exactly once. The navigation keeps the Java spelling (parent).",
    "Java types were mapped as: Integer -> int (or int? where the column is nullable), BigDecimal -> decimal, boolean -> bool, String -> string / string?. [Required] was applied only to String columns that are NOT NULL; [MaxLength] mirrors the declared lengths. The declared precision of the DECIMAL(18,4) columns is not repeated, since no schema is generated and no query depends on it.",
    "HQL sum() over an Integer column yields a Long in Java; the EF translation of g.Sum(x => x.ParentDepartmentId) yields int?. It is assumed the caller compares the values numerically rather than by CLR type.",
    "No ORDER BY was added anywhere: the JPQL sources have none, so row order is whatever the database returns.",
    "No tool, no external source and no context beyond this message was used; the whole translation was written from the message alone, and nothing was searched, downloaded, executed or read from disk."
  ]
}
```