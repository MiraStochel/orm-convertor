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

    public string Name { get; set; }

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
    public string Description { get; set; }
    public int Quantity { get; set; }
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
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    public string Name { get; set; }
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabels
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindProductLineDescriptionsRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string? Descriptions { get; set; }
}

public static class FindProductLineDescriptions
{
    private const string Sql =
        @"SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(ol.[Description], '; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20";

    public static IQueryable<FindProductLineDescriptionsRow> FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindProductLineDescriptionsRow>(Sql);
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

public static class FindParentSumByName
{
    public static IQueryable FindParentSumByName(DbContext ctx)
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabel
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindAllocationNotesRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public string? Notes { get; set; }
}

public static class FindAllocationNotes
{
    private const string Sql =
        @"SELECT a.[CompanyId] AS [CompanyId], a.[OrderId] AS [OrderId], a.[LineNumber] AS [LineNumber],
       STRING_AGG(a.[Notes], '; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]";

    public static IQueryable<FindAllocationNotesRow> FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindAllocationNotesRow>(Sql);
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

public static class FindProductsAtOrAboveLinkSum
{
    public static IQueryable<int> FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => l.LinkId))
            .Select(p => p.ProductId);
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNames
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
  "model": "Qwen3 (Qwen, large language model by Alibaba Group)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All six entity classes of the input are declared in one entity file (Shop.cs, as in the worked example) in the namespace Shop; each keeps its input name and its column-matching property names.",
    "JPQL concat(...) is read as NULL-propagating concatenation, i.e. concat(a,' (',b,')') is NULL when b is NULL. It is written with the C# '+' operator, which EF Core translates to the T-SQL '+' operator; with CONCAT_NULL_YIELDS_NULL on that yields NULL. This reading is forced by FindDisplayNames, whose coalesce(...) is only meaningful if concat can return NULL.",
    "FindDisplayNames' coalesce(concat(...), c.Name) is written as the equivalent conditional 'c.Notes == null ? c.Name : c.Name + \" (\" + c.Notes + \")\"' (a CASE expression). Because T-SQL '+' is NULL-propagating and Name is NOT NULL, the two forms return identical rows in every case.",
    "FindProductLineDescriptions and FindAllocationNotes use listagg(...) within group (order by ...), for which EF Core LINQ has no translation; they are written as T-SQL STRING_AGG(...) WITHIN GROUP (ORDER BY ...) statements (SQL Server 2022, compatibility level 160) executed through ctx.Database.SqlQueryRaw, and the statement is repeated in a .sql file. STRING_AGG skips NULL inputs (relevant for the nullable ShopOrderLineAllocations.Notes) and yields NULL when a group or the correlated subquery has no rows, matching listagg.",
    "The row types returned by the two raw-SQL queries (FindProductLineDescriptionsRow, FindAllocationNotesRow) are public classes declared in the query files, with a parameterless constructor and settable properties, so that SqlQueryRaw can shape the result columns (aliased exactly as the JPQL aliases) into them. They are not entity files, so the caller does not register them as entity types.",
    "The scalar property ShopDepartment.ParentDepartmentId (insertable=false, updatable=false in the input) is mapped as an ordinary int? column, and the @ManyToOne navigation is kept as a nullable self-referencing navigation whose foreign-key property is that same scalar column ([ForeignKey(nameof(ParentDepartmentId))]). No query uses the navigation, so it cannot change any result; it is mapped only to keep the input's members.",
    "ShopCustomer.CustomerId is an IDENTITY column, so it carries [DatabaseGenerated(DatabaseGeneratedOption.Identity)]; other keys use [Key], and composite keys use [PrimaryKey] with the input's column order.",
    "CLR types were chosen to match the DDL: INT -> int, DECIMAL(18,4) -> decimal, BIT -> bool, NVARCHAR/VARCHAR -> string, with NULL-able columns as nullable members. Column length, Unicode and decimal precision are not annotated, because the caller performs no schema generation or validation and all queries only read; no data type or value is affected by these annotations.",
    "FindProductsAtOrAboveLinkSum keeps JPQL's comparison against a correlated SUM: when a product has no links the subquery is NULL and 'p.ProductId >= NULL' is unknown, so the row is dropped; EF Core's scalar SUM subquery behaves the same. The query has a single select item, so it returns the bare values as IQueryable<int>, which the rules allow.",
    "Every table name in the entity [Table] attributes and in the raw SQL texts is written with the schema '{{schema}}'.",
    "The two multi-aggregate raw queries carry no ORDER BY, as the source JPQL queries do; row ordering is left to the database.",
    "FindCustomersByLabel's 'like \\'%e%\\'' is written as Contains(\"e\"), which EF Core translates to LIKE '%e%' under the database collation SQL_Latin1_General_CP1_CI_AS, as Hibernate does."
  ]
}
```