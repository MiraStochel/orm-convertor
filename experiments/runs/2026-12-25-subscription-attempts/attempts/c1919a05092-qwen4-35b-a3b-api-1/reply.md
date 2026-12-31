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

    [Column("Name")]
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    [MaxLength(400)]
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

    [Column("Description")]
    [Required]
    [MaxLength(200)]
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

    [Column("Notes")]
    [MaxLength(400)]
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

    [Column("ProductName")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Column("Sku")]
    [Required]
    [MaxLength(32)]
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

    [Column("Name")]
    [Required]
    [MaxLength(100)]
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
    private const string Sql = @"SELECT [CustomerId] AS [CustomerId], CONCAT([Name], ' (', [Notes], ')') AS [Label]
FROM {{schema}}.ShopCustomers";

    public static IQueryable<object> FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>().SqlQueryRaw<Row>(Sql);
    }

    public sealed class Row
    {
        public int CustomerId { get; set; }

        public string Label { get; set; } = null!;
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery

```sql
SELECT [CustomerId] AS [CustomerId], CONCAT([Name], ' (', [Notes], ')') AS [Label]
FROM {{schema}}.ShopCustomers
```

FILE: FindProductLineDescriptions.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptions
{
    private const string Sql = @"SELECT [p].[ProductId] AS [ProductId], [p].[ProductName] AS [ProductName],
       (SELECT STRING_AGG([ol].[Description], '; ') WITHIN GROUP (ORDER BY [ol].[LineNumber] ASC)
        FROM {{schema}}.ShopOrderLines [ol]
        WHERE [ol].[ProductId] = [p].[ProductId] AND [ol].[Quantity] > 2) AS [Descriptions]
FROM {{schema}}.ShopProducts [p]
WHERE [p].[UnitPrice] > 20";

    public static IQueryable<object> FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Set<ShopProduct>().SqlQueryRaw<Row>(Sql);
    }

    public sealed class Row
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public string? Descriptions { get; set; }
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery

```sql
SELECT [p].[ProductId] AS [ProductId], [p].[ProductName] AS [ProductName],
       (SELECT STRING_AGG([ol].[Description], '; ') WITHIN GROUP (ORDER BY [ol].[LineNumber] ASC)
        FROM {{schema}}.ShopOrderLines [ol]
        WHERE [ol].[ProductId] = [p].[ProductId] AND [ol].[Quantity] > 2) AS [Descriptions]
FROM {{schema}}.ShopProducts [p]
WHERE [p].[UnitPrice] > 20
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
            .Select(g => new { Name = g.Key, ParentSum = g.Sum(d => d.ParentDepartmentId) });
    }
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabel
{
    private const string Sql = @"SELECT [CustomerId] AS [CustomerId], [Name] AS [Name]
FROM {{schema}}.ShopCustomers
WHERE CONCAT([Name], ' ', [Notes]) LIKE '%e%'";

    public static IQueryable<object> FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>().SqlQueryRaw<Row>(Sql);
    }

    public sealed class Row
    {
        public int CustomerId { get; set; }

        public string Name { get; set; } = null!;
    }
}
```

FILE: FindCustomersByLabel.sql | SqlQuery

```sql
SELECT [CustomerId] AS [CustomerId], [Name] AS [Name]
FROM {{schema}}.ShopCustomers
WHERE CONCAT([Name], ' ', [Notes]) LIKE '%e%'
```

FILE: FindAllocationNotes.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotes
{
    private const string Sql = @"SELECT [CompanyId] AS [CompanyId], [OrderId] AS [OrderId], [LineNumber] AS [LineNumber],
       STRING_AGG([Notes], '; ') WITHIN GROUP (ORDER BY [AllocationId] ASC) AS [Notes]
FROM {{schema}}.ShopOrderLineAllocations
GROUP BY [CompanyId], [OrderId], [LineNumber]";

    public static IQueryable<object> FindAllocationNotes(DbContext ctx)
    {
        return ctx.Set<ShopOrderLineAllocation>().SqlQueryRaw<Row>(Sql);
    }

    public sealed class Row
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
SELECT [CompanyId] AS [CompanyId], [OrderId] AS [OrderId], [LineNumber] AS [LineNumber],
       STRING_AGG([Notes], '; ') WITHIN GROUP (ORDER BY [AllocationId] ASC) AS [Notes]
FROM {{schema}}.ShopOrderLineAllocations
GROUP BY [CompanyId], [OrderId], [LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSum
{
    private const string Sql = @"SELECT [p].[ProductId] AS [ProductId]
FROM {{schema}}.ShopProducts [p]
WHERE [p].[ProductId] >= (SELECT SUM([l].[LinkId])
                          FROM {{schema}}.ShopProductLinks [l]
                          WHERE [l].[FromProductId] = [p].[ProductId])";

    public static IQueryable<object> FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        return ctx.Set<ShopProduct>().SqlQueryRaw<Row>(Sql);
    }

    public sealed class Row
    {
        public int ProductId { get; set; }
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.sql | SqlQuery

```sql
SELECT [p].[ProductId] AS [ProductId]
FROM {{schema}}.ShopProducts [p]
WHERE [p].[ProductId] >= (SELECT SUM([l].[LinkId])
                          FROM {{schema}}.ShopProductLinks [l]
                          WHERE [l].[FromProductId] = [p].[ProductId])
```

FILE: FindDisplayNames.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNames
{
    private const string Sql = @"SELECT [CustomerId] AS [CustomerId],
       COALESCE(CONCAT([Name], ' (', [Notes], ')'), [Name]) AS [DisplayName]
FROM {{schema}}.ShopCustomers";

    public static IQueryable<object> FindDisplayNames(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>().SqlQueryRaw<Row>(Sql);
    }

    public sealed class Row
    {
        public int CustomerId { get; set; }

        public string? DisplayName { get; set; }
    }
}
```

FILE: FindDisplayNames.sql | SqlQuery

```sql
SELECT [CustomerId] AS [CustomerId],
       COALESCE(CONCAT([Name], ' (', [Notes], ')'), [Name]) AS [DisplayName]
FROM {{schema}}.ShopCustomers
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not identifiable from this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "JPQL concat(null semantics): I assumed Hibernate renders concat(...) on SQL Server as the T-SQL CONCAT function, which treats a NULL argument as the empty string. So concat(c.Name,' (',c.Notes,')') is 'Name ()' when Notes is NULL, and in FindDisplayNames the COALESCE is in practice a no-op (its second branch is kept literally anyway). If the source instead propagates NULLs (T-SQL '+'), the rows of FindCustomerLabels, FindCustomersByLabel and FindDisplayNames that have a NULL Notes would differ.",
    "JPQL listagg(x, '; ') within group (order by y asc) is translated as STRING_AGG(x, '; ') WITHIN GROUP (ORDER BY y ASC); both skip NULL values and yield NULL for a group with no non-NULL value, so FindAllocationNotes and FindProductLineDescriptions match. The correlated scalar subquery of FindProductLineDescriptions yields NULL for products with no qualifying line.",
    "FindProductsAtOrAboveLinkSum: the correlated SUM in the source returns NULL for a product without links, which makes the '>=' comparison UNKNOWN and excludes the row. I wrote the predicate literally in T-SQL rather than in LINQ, because a LINQ Sum over a non-nullable int would return 0 for an empty set (and 'int >= int?' does not compile in a Where predicate); the literal SQL preserves the NULL semantics. The result is a one-column projection, returned as an object with the member ProductId (allowed: a one-column query 'may' return bare values, and EF Core raw SQL needs a named type).",
    "FindParentSumByName is translated in LINQ (GroupBy + Sum) instead of raw SQL; the nullable int? column yields SUM(...) = NULL for a group whose parents are all NULL, as in the source.",
    "JPQL sum over an Integer column returns Long in Hibernate; I project ParentSum as int? (the column type). If the comparison of row values is type-sensitive rather than numeric, this member's CLR type would differ from the source's Long.",
    "The Java composite-key classes ShopOrderLine.OrderLineId and ShopOrderLineAllocation.OrderLineAllocationId are not translated: Entity Framework Core declares composite keys with the [PrimaryKey] class attribute and has no key-class concept, so the key properties on the entity carry the same names and columns.",
    "ShopDepartment: the scalar ParentDepartmentId column and the self-referencing ManyToOne are represented by a single mapped property used as the foreign key of the 'parent' navigation ([ForeignKey(nameof(ParentDepartmentId))]), because EF Core may not map two properties to one column. Hibernate's insertable/updatable=false on the scalar column has no EF Core attribute equivalent and is irrelevant for read-only queries. The navigation is optional (nullable FK).",
    "Column lengths from the DDL are added as [MaxLength] and the money columns as TypeName = \"decimal(18,4)\" for fidelity; none of these affect the rows returned by the queries. [Required] is added where the input marked nullable = false on string columns.",
    "Query methods return IQueryable<object> (IQueryable<Row> converts by covariance) and are named exactly like the source .jpql files; each query file also contains a public nested projection class whose property names are the source select-list aliases, in the source's order, because EF Core raw SQL needs a named result type. FindParentSumByName projects an anonymous type with the members Name and ParentSum.",
    "No ORDER BY was added: the source queries have none, so row order is not part of the source contract.",
    "Raw SQL is issued through SqlQueryRaw on ctx.Set<TEntity>() (the API named in the task); the SQL text of every statement is also given as a SqlQuery file with {{schema}} written before every table, including inside the raw SQL strings.",
    "String literals in the SQL are written without the N prefix (they contain only ASCII), so they behave as the same literals Hibernate would have sent; the data is assumed to be ASCII."
  ]
}
```