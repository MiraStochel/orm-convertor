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

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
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

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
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

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}

[NotMapped]
public class FindProductLineDescriptionsRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? Descriptions { get; set; }
}

[NotMapped]
public class FindAllocationNotesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}
```

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new { CustomerId = c.CustomerId, Label = c.Name + " (" + c.Notes + ")" });
    }
}
```

FILE: FindProductLineDescriptionsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindProductLineDescriptionsRow>(
            """
            SELECT p.[ProductId] AS [ProductId],
                   p.[ProductName] AS [ProductName],
                   (SELECT STUFF((SELECT N'; ' + ol.[Description]
                                  FROM [{{schema}}].[ShopOrderLines] AS ol
                                  WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2
                                  ORDER BY ol.[LineNumber] ASC
                                  FOR XML PATH(N''), TYPE).value(N'.', N'NVARCHAR(MAX)'), 1, 2, N'')) AS [Descriptions]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[UnitPrice] > 20
            """);
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName],
       (SELECT STUFF((SELECT N'; ' + ol.[Description]
                      FROM [{{schema}}].[ShopOrderLines] AS ol
                      WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2
                      ORDER BY ol.[LineNumber] ASC
                      FOR XML PATH(N''), TYPE).value(N'.', N'NVARCHAR(MAX)'), 1, 2, N'')) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20
```

FILE: FindParentSumByNameQuery.cs | CSharpQuery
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
            .Select(g => new { Name = g.Key, ParentSum = g.Sum(d => (long?)d.ParentDepartmentId) });
    }
}
```

FILE: FindCustomersByLabelQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
            .Select(c => new { CustomerId = c.CustomerId, Name = c.Name });
    }
}
```

FILE: FindAllocationNotesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindAllocationNotesRow>(
            """
            SELECT g.[CompanyId] AS [CompanyId],
                   g.[OrderId] AS [OrderId],
                   g.[LineNumber] AS [LineNumber],
                   (SELECT STUFF((SELECT N'; ' + a.[Notes]
                                  FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                                  WHERE a.[CompanyId] = g.[CompanyId]
                                    AND a.[OrderId] = g.[OrderId]
                                    AND a.[LineNumber] = g.[LineNumber]
                                    AND a.[Notes] IS NOT NULL
                                  ORDER BY a.[AllocationId] ASC
                                  FOR XML PATH(N''), TYPE).value(N'.', N'NVARCHAR(MAX)'), 1, 2, N'')) AS [Notes]
            FROM (SELECT [CompanyId], [OrderId], [LineNumber]
                  FROM [{{schema}}].[ShopOrderLineAllocations]
                  GROUP BY [CompanyId], [OrderId], [LineNumber]) AS g
            """);
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT g.[CompanyId] AS [CompanyId],
       g.[OrderId] AS [OrderId],
       g.[LineNumber] AS [LineNumber],
       (SELECT STUFF((SELECT N'; ' + a.[Notes]
                      FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                      WHERE a.[CompanyId] = g.[CompanyId]
                        AND a.[OrderId] = g.[OrderId]
                        AND a.[LineNumber] = g.[LineNumber]
                        AND a.[Notes] IS NOT NULL
                      ORDER BY a.[AllocationId] ASC
                      FOR XML PATH(N''), TYPE).value(N'.', N'NVARCHAR(MAX)'), 1, 2, N'')) AS [Notes]
FROM (SELECT [CompanyId], [OrderId], [LineNumber]
      FROM [{{schema}}].[ShopOrderLineAllocations]
      GROUP BY [CompanyId], [OrderId], [LineNumber]) AS g
```

FILE: FindProductsAtOrAboveLinkSumQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (long?)l.LinkId))
            .Select(p => new { ProductId = p.ProductId });
    }
}
```

FILE: FindDisplayNamesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new { CustomerId = c.CustomerId, DisplayName = (c.Name + " (" + c.Notes + ")") ?? c.Name });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written verbatim as the schema of every table in table attributes, mapping attributes and SQL text.",
    "Entity classes keep the Java class and field names. The table ShopOrders has no Java entity in the input, so no entity class is written for it and no navigation refers to it.",
    "Hibernate's concat on SQL Server is assumed to propagate NULL, as the plus operator does with CONCAT_NULL_YIELDS_NULL on. Under this assumption FindCustomerLabels, FindCustomersByLabel and FindDisplayNames yield a NULL Label or NULL concatenation when Notes is NULL, and FindDisplayNames falls back to Name. If Hibernate instead rendered concat with T-SQL CONCAT (NULL as empty text), those three queries would differ on rows with NULL Notes.",
    "The HQL listagg ... within group clauses are taken to mean an ordered concatenation that skips NULL values and yields NULL for an empty or all-NULL group.",
    "SQL Server STRING_AGG is not used, because I believe its WITHIN GROUP clause does not accept an ordering on SQL Server. Ordered concatenation is written with FOR XML PATH and STUFF, which is run as SQL text through SqlQueryRaw.",
    "Ties in the ordering (equal LineNumber in FindProductLineDescriptions across different orders, equal AllocationId in FindAllocationNotes across different groups are impossible because of the key) are left to the database, since the source query leaves them undefined. Text values containing control characters or unusual whitespace may not round-trip through FOR XML PATH exactly.",
    "FindProductLineDescriptions and FindAllocationNotes return unmapped row classes FindProductLineDescriptionsRow and FindAllocationNotesRow, marked NotMapped in Shop.cs and used as the element type of Database.SqlQueryRaw. These rows are not entity types.",
    "sum over an Integer column returns Long in Hibernate, so the LINQ sums cast the column to long? before summing. An empty sum yields NULL in both the source and the translation.",
    "FindProductsAtOrAboveLinkSum keeps the correlated subquery as a nested DbSet query; a product without links gets a NULL sum and is excluded, as in the source.",
    "The source queries have no ORDER BY, so the rows are compared as multisets.",
    "Keys that are not identity columns in the database (ShopProduct, ShopDepartment, ShopProductLink, and the composite keys) carry DatabaseGenerated None or no generation, while ShopCustomer.CustomerId is an identity column.",
    "The navigation parent is kept, mapped to ParentDepartmentId with a ForeignKey attribute, because the input maps it as a ManyToOne. The scalar ParentDepartmentId is kept as the Java entity has it.",
    "The decimal columns carry the TypeName decimal(18,4) and the VARCHAR column Sku carries varchar(32), to match the database types.",
    "Query classes are named after the query with the suffix Query, and each method has the name of its query. The file names follow the class names.",
    "No tool, search, file or code host was used, and the code was not compiled or run; the report is written from knowledge alone."
  ]
}
```