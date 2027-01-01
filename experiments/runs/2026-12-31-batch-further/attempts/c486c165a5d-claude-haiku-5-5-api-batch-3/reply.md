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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Table("ShopOrderLines", Schema = "{{schema}}")]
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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<ProductLineDescription>(Sql);
    }

    private const string Sql = """
        SELECT p.[ProductId] AS [ProductId],
               p.[ProductName] AS [ProductName],
               (SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC, ol.[CompanyId] ASC, ol.[OrderId] ASC)
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[UnitPrice] > 20
        """;

    public sealed class ProductLineDescription
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC, ol.[CompanyId] ASC, ol.[OrderId] ASC)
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
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new { Name = g.Key, ParentSum = g.Sum(d => (long?)d.ParentDepartmentId) });
    }
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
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

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<AllocationNotes>(Sql);
    }

    private const string Sql = """
        SELECT a.[CompanyId] AS [CompanyId],
               a.[OrderId] AS [OrderId],
               a.[LineNumber] AS [LineNumber],
               STRING_AGG(a.[Notes], N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
        FROM [{{schema}}].[ShopOrderLineAllocations] AS a
        GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
        """;

    public sealed class AllocationNotes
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
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();
        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= links
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (int?)l.LinkId))
            .Select(p => new { ProductId = p.ProductId });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate 7 renders the JPQL concat on SQL Server as the + operator, so a NULL argument makes the whole result NULL. The LINQ translations use + without COALESCE, which gives the same NULL propagation. If Hibernate instead treats NULL as empty text (CONCAT), the affected queries (FindCustomerLabels, FindCustomersByLabel, FindDisplayNames) must add COALESCE around the nullable Notes operand.",
    "EF Core 10 cannot translate an ordered string aggregate (the excerpt lists WITHIN GROUP ordering for string.Concat only from EF Core 11), so FindProductLineDescriptions and FindAllocationNotes are written as T-SQL through SqlQueryRaw, with the same SQL in a .sql file. Both SQL texts have no trailing semicolon and no top-level ORDER BY, so EF Core can wrap them as subqueries.",
    "The listagg in FindProductLineDescriptions orders by LineNumber only. Ties across orders are not defined by the source, so ORDER BY adds CompanyId and OrderId as tie-breakers. Descriptions are NOT NULL, and an empty set yields NULL, as the source does.",
    "In FindAllocationNotes, STRING_AGG skips NULL notes like the standard listagg, and AllocationId is unique within each group, so the ordering is deterministic.",
    "A Hibernate sum over an integer column returns Long. FindParentSumByName therefore selects (long?) of ParentDepartmentId, so an all-NULL group yields NULL and the type is bigint.",
    "FindProductsAtOrAboveLinkSum uses Sum over (int?) so EF Core does not wrap the result in COALESCE(..., 0). The source yields NULL for a product without links, and the comparison then excludes that product.",
    "SqlQueryRaw accepts the nested public result classes (ProductLineDescription, AllocationNotes), which are not in the entity files and therefore are not registered as entity types. These classes are unmapped result types, which EF Core 8 and later accept.",
    "The table ShopOrders has no input entity, so no entity class maps it. The foreign keys from ShopOrderLines to ShopOrders and to ShopCustomers are not modelled as navigations, because the input has none.",
    "Non-identity primary keys (ShopProduct, ShopDepartment, ShopProductLink and the composite keys) carry DatabaseGenerated None, because the database columns are not IDENTITY. ShopCustomer.CustomerId is IDENTITY.",
    "Sku is mapped to varchar(32) through the column TypeName, and the monetary columns to decimal(18,4). The field parent keeps the input's lower-case name and is mapped as a navigation through ParentDepartmentId.",
    "Query methods are named after their .jpql file, and their classes carry the suffix Query so that the class and method names differ. Projections return the non-generic IQueryable, and their members carry the aliases of the select list.",
    "The LIKE in FindCustomersByLabel uses the CI collation of the database, which matches the source behaviour.",
    "No outer ORDER BY is added to any query, because the source has none and the caller must compare the rows as a set."
  ]
}
```