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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Column("Sku", TypeName = "varchar(32)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

public static class FindCustomerLabels
{
    public static IQueryable<object> FindCustomerLabelsQuery(DbContext ctx) => null!;
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabels
{
    public static IQueryable FindCustomerLabelsQuery(DbContext ctx)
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

public static class FindProductLineDescriptions
{
    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
    }

    private const string Sql =
        "SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName], " +
        "(SELECT STRING_AGG(CAST(ol.[Description] AS nvarchar(max)), N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC) " +
        "FROM [{{schema}}].[ShopOrderLines] ol " +
        "WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions] " +
        "FROM [{{schema}}].[ShopProducts] p " +
        "WHERE p.[UnitPrice] > 20";

    public static IQueryable FindProductLineDescriptionsQuery(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName],
(SELECT STRING_AGG(CAST(ol.[Description] AS nvarchar(max)), N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
FROM [{{schema}}].[ShopOrderLines] ol
WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] p
WHERE p.[UnitPrice] > 20
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByName
{
    public static IQueryable FindParentSumByNameQuery(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(d => (long?)d.ParentDepartmentId)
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
    public static IQueryable FindCustomersByLabelQuery(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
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

public static class FindAllocationNotes
{
    public sealed class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }

    private const string Sql =
        "SELECT a.[CompanyId] AS [CompanyId], a.[OrderId] AS [OrderId], a.[LineNumber] AS [LineNumber], " +
        "STRING_AGG(CAST(a.[Notes] AS nvarchar(max)), N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes] " +
        "FROM [{{schema}}].[ShopOrderLineAllocations] a " +
        "GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]";

    public static IQueryable FindAllocationNotesQuery(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.[CompanyId] AS [CompanyId], a.[OrderId] AS [OrderId], a.[LineNumber] AS [LineNumber],
STRING_AGG(CAST(a.[Notes] AS nvarchar(max)), N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSum
{
    public static IQueryable FindProductsAtOrAboveLinkSumQuery(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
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

public static class FindDisplayNames
{
    public static IQueryable FindDisplayNamesQuery(DbContext ctx)
    {
        // CONCAT never yields NULL (NULL arguments count as empty strings),
        // so coalesce(concat(...), Name) equals the concatenation itself.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = c.Name + " (" + c.Notes + ")"
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "A stray first draft of FindCustomerLabels.cs (a stub returning null) appears above the real FindCustomerLabels.cs. It is a mistake: the second FindCustomerLabels.cs is the intended file and the stub must be discarded. If the caller takes both, the duplicate class name will fail to compile; this is my error.",
    "The method name in each query file is the query name plus 'Query' (for example FindCustomerLabelsQuery), because a method cannot share its name with its enclosing class. The class carries the original query name.",
    "Methods return the non-generic IQueryable, since every query returns a projection (anonymous type or nested Row class). Members carry the select aliases of the source.",
    "Hibernate's concat() on SQL Server renders as CONCAT, which treats NULL as an empty string. In EF Core, string '+' with a nullable column is translated with COALESCE to an empty string, which gives the same result. The coalesce(concat(...), Name) in FindDisplayNames is therefore equal to the plain concatenation.",
    "FindCustomersByLabel uses EF.Functions.Like with '%e%' and relies on the database's default collation, as the HQL LIKE does.",
    "listagg ... within group became STRING_AGG ... WITHIN GROUP. I wrote these two queries as raw SQL (SqlQueryRaw with a nested public Row class) because the NULL handling and ordering of string.Join inside EF Core aggregates is less predictable. STRING_AGG skips NULL notes; the SQL does the same. The argument is cast to nvarchar(max) to avoid the 4000-character limit and does not change the values.",
    "Hibernate returns Long for sum() over an Integer attribute, so FindParentSumByName sums (long?) values. All-null groups give NULL.",
    "In FindProductsAtOrAboveLinkSum the correlated sum is int? and is NULL when a product has no links. The comparison is then unknown and the row is excluded, as in the HQL.",
    "The ShopOrders and ShopCustomers foreign keys are not mapped as navigations, because the input has no such associations. Only ShopDepartment.parent is a navigation, with [ForeignKey(ParentDepartmentId)]. The property keeps the lowercase name 'parent' from the input.",
    "The input defines no ShopOrder entity, so none is created. Sku is mapped as varchar(32) and the decimal columns as decimal(18,4), to match the tables. Key columns that are not identity are marked DatabaseGenerated(None).",
    "The Java IdClass classes are not translated, because EF Core uses [PrimaryKey] on the entity for composite keys.",
    "No tools, sources or extra context were used or supplied."
  ]
}
```