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
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new { CustomerId = c.CustomerId, Label = c.Name + " (" + c.Notes + ")" });
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
    }

    private const string Sql = """
        SELECT p.[ProductId] AS [ProductId],
               p.[ProductName] AS [ProductName],
               (SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[UnitPrice] > 20
        """;

    public static IQueryable FindProductLineDescriptions(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<Row>(Sql);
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
    public static IQueryable FindParentSumByName(DbContext ctx) =>
        ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new { Name = g.Key, ParentSum = g.Sum(d => d.ParentDepartmentId) });
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Where(c => EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
            .Select(c => new { CustomerId = c.CustomerId, Name = c.Name });
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public sealed class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }

    private const string Sql = """
        SELECT a.[CompanyId] AS [CompanyId],
               a.[OrderId] AS [OrderId],
               a.[LineNumber] AS [LineNumber],
               STRING_AGG(a.[Notes], N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
        FROM [{{schema}}].[ShopOrderLineAllocations] AS a
        GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
        """;

    public static IQueryable FindAllocationNotes(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<Row>(Sql);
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
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx) =>
        ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (int?)l.LinkId))
            .Select(p => new { ProductId = p.ProductId });
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new { CustomerId = c.CustomerId, DisplayName = (c.Name + " (" + c.Notes + ")") ?? c.Name });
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
    "The JPQL concat() of Hibernate 7.4 on SQL Server is assumed to yield NULL when any argument is NULL (as the SQL + operator does with CONCAT_NULL_YIELDS_NULL on). The translation uses the C# + operator, which EF Core renders as SQL +. If Hibernate instead renders concat as T-SQL CONCAT (NULL as empty string), FindCustomerLabels, FindCustomersByLabel and FindDisplayNames would differ for rows with Notes NULL.",
    "coalesce(...) is translated as C# ?? (COALESCE in SQL).",
    "listagg(x, sep) within group (order by ...) is assumed to become STRING_AGG(x, sep) WITHIN GROUP (ORDER BY ...), which SQL Server 2022 accepts; STRING_AGG skips NULL values and returns NULL for an empty group, as listagg is assumed to do.",
    "EF Core has no LINQ translation for listagg/STRING_AGG, so FindProductLineDescriptions and FindAllocationNotes are written as SQL through Database.SqlQueryRaw<T>; their SQL is duplicated in the .sql files and as a literal in the C# files. Their result classes (nested Row, public, inside the static query class) are not entity types and are not registered.",
    "The raw SQL has no trailing semicolon, so it can be wrapped as a derived table by EF Core.",
    "The source queries have no ORDER BY at the top level, so row order is not part of the contract; the translations have no top-level ORDER BY either. In FindProductLineDescriptions the ordering inside STRING_AGG is by LineNumber only, as in the source; LineNumber values can repeat across orders, so the order of equal LineNumber descriptions is not determined in either engine.",
    "sum(d.ParentDepartmentId) in JPQL returns a Long in Hibernate; the translation returns int? as SQL SUM over INT does. Values are equal; all-NULL groups yield NULL in both.",
    "In FindProductsAtOrAboveLinkSum the subquery sum is cast to int? so that an empty subquery yields NULL (and the comparison is false), as in the source; a non-nullable Sum would be coalesced to 0 by EF Core and would wrongly include products without links.",
    "LIKE '%e%' is rendered by EF.Functions.Like over the concatenation of Name, a space and Notes; the database collation SQL_Latin1_General_CP1_CI_AS governs case folding in both.",
    "Query methods return the non-generic IQueryable because every query returns a projection; the element types are anonymous types or the nested Row classes.",
    "ShopOrders (table) has no Java entity in the input, so no entity class is written for it; ShopOrderLine and ShopOrderLineAllocation have no navigation properties, so no relationships are configured for them. The only navigation is ShopDepartment.parent, a self-reference on ParentDepartmentId.",
    "The Java composite id classes (OrderLineId, OrderLineAllocationId) are replaced by [PrimaryKey] on the entity classes, as the composite key mapping requires.",
    "ShopDepartment.ParentDepartmentId is insertable=false and updatable=false in the input; that cannot be expressed with attributes alone, so the property is settable. The translated code writes nothing, so this does not affect the queries.",
    "Key properties that are not IDENTITY in the table (all but ShopCustomer.CustomerId) carry DatabaseGenerated(None), so EF Core does not treat them as generated.",
    "Sku is mapped as varchar(32) with TypeName, the other strings as nvarchar with MaxLength, matching the table definition; decimal columns are decimal(18,4).",
    "The Java package Shop is the namespace Shop; the schema placeholder {{schema}} is written in every Table attribute and every SQL text.",
    "The C# query classes are named <Method>Query, because a class cannot carry the same name as its member method."
  ]
}
```