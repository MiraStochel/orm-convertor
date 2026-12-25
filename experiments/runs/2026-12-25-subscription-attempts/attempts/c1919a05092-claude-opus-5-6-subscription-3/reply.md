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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    // CONCAT() of SQL Server treats a NULL argument as an empty string.
    public static IQueryable FindCustomerLabels(DbContext ctx)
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

public class ProductLineDescriptionsRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}

public static class FindProductLineDescriptionsQuery
{
    // SQL, because STRING_AGG has to stay NULL for a product without a matching line.
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<ProductLineDescriptionsRow>(
            """
            SELECT p.[ProductId] AS [ProductId],
                   p.[ProductName] AS [ProductName],
                   (SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
                    FROM [{{schema}}].[ShopOrderLines] AS ol
                    WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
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
       (SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    // EF Core turns an empty SUM into 0; the source query returns NULL for a group
    // in which every ParentDepartmentId is NULL.
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(d => d.ParentDepartmentId != null) == 0
                    ? (long?)null
                    : g.Sum(d => (long?)d.ParentDepartmentId)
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
    // CONCAT() of SQL Server treats a NULL argument as an empty string.
    public static IQueryable FindCustomersByLabel(DbContext ctx)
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

public class AllocationNotesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}

public static class FindAllocationNotesQuery
{
    // SQL, because STRING_AGG has to skip NULL notes and stay NULL for a group without any note.
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<AllocationNotesRow>(
            """
            SELECT a.[CompanyId] AS [CompanyId],
                   a.[OrderId] AS [OrderId],
                   a.[LineNumber] AS [LineNumber],
                   STRING_AGG(a.[Notes], N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
            """);
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.[CompanyId] AS [CompanyId],
       a.[OrderId] AS [OrderId],
       a.[LineNumber] AS [LineNumber],
       STRING_AGG(a.[Notes], N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    // The sum of the source query is NULL for a product without links, which excludes the product;
    // EF Core turns that sum into 0, so the existence of a link is tested explicitly.
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        return ctx.Set<ShopProduct>()
            .Where(p => links.Any(l => l.FromProductId == p.ProductId)
                && p.ProductId >= links
                    .Where(l => l.FromProductId == p.ProductId)
                    .Sum(l => l.LinkId))
            .Select(p => new
            {
                ProductId = p.ProductId
            });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    // CONCAT() of SQL Server never returns NULL, so the fallback of the source's
    // coalesce(concat(...), c.Name) is never reached and is left out.
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = c.Name + " (" + (c.Notes ?? "") + ")"
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was not used in the translation.",
    "The interface supplied environment information (working directory, operating system, shell, current date, model name); only the model name was used, for this report.",
    "The interface supplied a system prompt with general agent instructions; it did not influence the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the behaviour of Hibernate and of EF Core is stated from knowledge.",
    "Hibernate 7.4 renders concat() on SQL Server as the native CONCAT() function, which treats NULL as an empty string. FindCustomerLabels, FindCustomersByLabel and FindDisplayNames therefore use (c.Notes ?? \"\"). If Hibernate rendered the + operator instead, rows with NULL Notes would differ.",
    "Because CONCAT() never returns NULL, the coalesce fallback to c.Name in FindDisplayNames is unreachable and was left out; a customer without notes gets 'Name ()'.",
    "Hibernate renders listagg on SQL Server as STRING_AGG ... WITHIN GROUP without a cast for string arguments. NULL values are skipped, and an empty or all-NULL set yields NULL. Both listagg queries are written as SQL through SqlQueryRaw, because the string.Join translation of EF Core returns an empty string instead of NULL.",
    "In FindProductLineDescriptions the source orders the aggregated descriptions by LineNumber only. Lines of different orders with equal LineNumber have no defined order in the source; no tie-breaker was added, so the SQL stays equivalent to the source.",
    "sum() over no non-NULL value is NULL in the source, while EF Core returns 0. FindParentSumByName restores the NULL with a conditional count, and FindProductsAtOrAboveLinkSum excludes products without links with an explicit Any().",
    "ParentSum is typed long? because Hibernate returns Long for the sum of an Integer attribute; the sum is computed as bigint, so it does not overflow where an int sum in the source would.",
    "The nested IdClass types OrderLineId and OrderLineAllocationId were not translated: EF Core expresses the composite keys with [PrimaryKey] and needs no key class.",
    "The Integer attributes of NOT NULL columns became int; ParentDepartmentId became int?. Lengths and column types were taken from the given table definitions.",
    "ParentDepartmentId is read-only in the source (insertable = false, updatable = false). In EF Core it is the foreign key property of the navigation parent and is therefore writable; this does not affect the queries.",
    "ShopOrders is not mapped, because the input contains no entity for it.",
    "The row classes ProductLineDescriptionsRow and AllocationNotesRow stand in the query files and are not registered as entity types by the caller; SqlQueryRaw maps them as unmapped result types.",
    "Each static class is named after its query with the suffix Query, and its method carries the exact name of the query.",
    "The source queries have no order by on the outer query, so none was added; the order of the rows is undefined in both versions."
  ]
}
```