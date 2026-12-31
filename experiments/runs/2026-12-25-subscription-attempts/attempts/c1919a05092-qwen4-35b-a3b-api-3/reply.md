FILE: ShopCustomer.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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

FILE: FindCustomerLabels.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable<object> FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class ProductLineDescription
{
    public int ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? Descriptions { get; set; }
}

public static class FindProductLineDescriptionsQuery
{
    private const string Sql = @"
SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber])
          FROM [{{schema}}].[ShopOrderLines] ol
         WHERE ol.[ProductId] = p.[ProductId]
           AND ol.[Quantity] > 2) AS [Descriptions]
  FROM [{{schema}}].[ShopProducts] p
 WHERE p.[UnitPrice] > 20";

    public static IQueryable<ProductLineDescription> FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Set<ShopProduct>().SqlQueryRaw<ProductLineDescription>(Sql);
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery

```sql
SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber])
          FROM [{{schema}}].[ShopOrderLines] ol
         WHERE ol.[ProductId] = p.[ProductId]
           AND ol.[Quantity] > 2) AS [Descriptions]
  FROM [{{schema}}].[ShopProducts] p
 WHERE p.[UnitPrice] > 20
```

FILE: FindParentSumByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable<object> FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(x => x.ParentDepartmentId)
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
    public static IQueryable<object> FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => (c.Name + " " + c.Notes).Contains("e"))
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

public class AllocationNotes
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}

public static class FindAllocationNotesQuery
{
    private const string Sql = @"
SELECT a.[CompanyId] AS [CompanyId],
       a.[OrderId] AS [OrderId],
       a.[LineNumber] AS [LineNumber],
       STRING_AGG(a.[Notes], N'; ') WITHIN GROUP (ORDER BY a.[AllocationId]) AS [Notes]
  FROM [{{schema}}].[ShopOrderLineAllocations] a
 GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]";

    public static IQueryable<AllocationNotes> FindAllocationNotes(DbContext ctx)
    {
        return ctx.Set<ShopOrderLineAllocation>().SqlQueryRaw<AllocationNotes>(Sql);
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery

```sql
SELECT a.[CompanyId] AS [CompanyId],
       a.[OrderId] AS [OrderId],
       a.[LineNumber] AS [LineNumber],
       STRING_AGG(a.[Notes], N'; ') WITHIN GROUP (ORDER BY a.[AllocationId]) AS [Notes]
  FROM [{{schema}}].[ShopOrderLineAllocations] a
 GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
```

FILE: FindDisplayNames.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable<object> FindDisplayNames(DbContext ctx)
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

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable<object> FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => l.LinkId))
            .Select(p => new
            {
                ProductId = p.ProductId
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - the Claude assistant; no explicit model version string was supplied to me in this conversation.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "JPQL concat is treated as null-propagating (T-SQL '+'): a NULL Notes makes the whole concatenation NULL. Evidence: FindDisplayNames wraps the same concat in coalesce(..., c.Name), which can only matter if concat yields NULL. EF Core's C# string '+' is assumed to be translated by the SQL Server provider to the T-SQL '+' operator, so the same null semantics hold.",
    "coalesce(a, b) is written as the conditional 'a-argument-is-null ? b : a', which EF Core translates to a CASE expression equivalent to COALESCE(concat(...), Name).",
    "like '%e%' is written as string.Contains(\"e\"); EF Core translates String.Contains to a LIKE/CHARINDEX predicate that matches the JPQL pattern under the database's case-insensitive collation. EF.Functions.Like was avoided only to keep the file free of provider-specific API risk; the resulting rows are the same.",
    "Oracle-style 'listagg(...) within group (order by ...)' has no EF Core LINQ equivalent that guarantees the ordering, so FindProductLineDescriptions and FindAllocationNotes are written as raw T-SQL with STRING_AGG ... WITHIN GROUP (ORDER BY ...) and executed through DbContext.Set<T>().SqlQueryRaw<T>(sql). The statement is also supplied as a .sql file and is inlined verbatim in the C# file (the caller compiles only C#, so the text has to be in the method).",
    "SqlQueryRaw<T> is assumed to project the raw result set into an arbitrary public class by matching result column names to property names; the two projection classes (ProductLineDescription, AllocationNotes) are declared in the query files and, per the rules, only public classes of entity files are registered as entity types, so they are not part of the model.",
    "Composite keys are declared with [PrimaryKey(...)] of Microsoft.EntityFrameworkCore, as the task states, placed on the entity class. The JPA @IdClass key classes (ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) have no EF Core equivalent and are not emitted, so that no unregistered/unkeyed public class enters the model.",
    "sum() over the nullable column ParentDepartmentId is kept nullable (int?) so that a group whose values are all NULL yields NULL, exactly as SQL SUM and Hibernate do; this relies on the nullable-overload Enumerable.Sum(IEnumerable<T>, Func<T, int?>).",
    "sum(l.LinkId) in FindProductsAtOrAboveLinkSum stays an int subquery used only inside the WHERE clause, so a NULL sum (product without links) excludes the row, as in the source query.",
    "Type mapping: Integer -> int (int? where the column is nullable), BigDecimal -> decimal, boolean -> bool, String -> string (string? where nullable). Hibernate's sum(Integer) returns Long while the EF projection yields int?; the numeric values are identical.",
    "[Required] and [MaxLength] mirror JPA nullable = false and the column lengths; NOT NULL on numeric/bool columns is conveyed by the non-nullable CLR types, so [Required] was not repeated on them. Sku is VARCHAR(32) but is mapped as an ordinary string with [MaxLength(32)] (no [Unicode(false)]), because no query reads it and the attribute adds no value to the results.",
    "The scalar ParentDepartmentId of ShopDepartment is mapped both as a property and as the foreign-key property of the self-referencing navigation 'parent' ([ForeignKey(nameof(ParentDepartmentId))]); JPA's insertable/updatable = false has no attribute equivalent in EF Core and is simply not expressed. The navigation is not used by any query, so it cannot change results.",
    "@GeneratedValue(IDENTITY) is mapped with [DatabaseGenerated(DatabaseGeneratedOption.Identity)].",
    "Query class names are '<QueryName>Query' because C# forbids a member name equal to its enclosing type name (CS0542); the method names, and hence the query names, are unchanged. Every method takes DbContext ctx and returns an unexecuted IQueryable; multi-column projections use anonymous types whose members carry the source aliases, and single-column ones do the same for uniformity.",
    "No context class, OnModelCreating, connection string or schema generation is provided, as required; nothing is created, altered or dropped and every table reference carries the {{schema}} placeholder."
  ]
}
```