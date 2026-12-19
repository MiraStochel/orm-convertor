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
    [Column("Name")]
    public string Name { get; set; } = null!;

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

    [Required]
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
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    [Required]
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

FILE: ProductLineDescriptionRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class ProductLineDescriptionRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}
```

FILE: AllocationNotesRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class AllocationNotesRow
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
    private const string Sql = """
        SELECT p.ProductId AS ProductId,
               p.ProductName AS ProductName,
               (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
                FROM {{schema}}.ShopOrderLines ol
                WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
        FROM {{schema}}.ShopProducts p
        WHERE p.UnitPrice > 20
        """;

    public static IQueryable<ProductLineDescriptionRow> FindProductLineDescriptions(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<ProductLineDescriptionRow>(Sql);
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId,
       p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM {{schema}}.ShopOrderLines ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts p
WHERE p.UnitPrice > 20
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
           .Select(g => new { Name = g.Key, ParentSum = g.Sum(d => (long?)d.ParentDepartmentId) });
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
    private const string Sql = """
        SELECT a.CompanyId AS CompanyId,
               a.OrderId AS OrderId,
               a.LineNumber AS LineNumber,
               STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
        FROM {{schema}}.ShopOrderLineAllocations a
        GROUP BY a.CompanyId, a.OrderId, a.LineNumber
        """;

    public static IQueryable<AllocationNotesRow> FindAllocationNotes(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<AllocationNotesRow>(Sql);
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.CompanyId AS CompanyId,
       a.OrderId AS OrderId,
       a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM {{schema}}.ShopOrderLineAllocations a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable<int> FindProductsAtOrAboveLinkSum(DbContext ctx) =>
        ctx.Set<ShopProduct>()
           .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                                         .Where(l => l.FromProductId == p.ProductId)
                                         .Sum(l => (int?)l.LinkId))
           .Select(p => p.ProductId);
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the schema of every table in table attributes and in SQL text, unchanged.",
    "Hibernate's concat on SQL Server is assumed to propagate NULL (rendered as the + operator). The translation uses C# string + with the nullable Notes column, so a NULL Notes yields a NULL label. This is why FindDisplayNames keeps its coalesce to Name. If Hibernate instead uses CONCAT semantics (NULL as empty), the label and LIKE expressions must be changed to coalesce Notes to an empty string.",
    "It is assumed that EF Core translates string + with a nullable operand to the SQL + operator without null compensation.",
    "The two listagg queries (FindProductLineDescriptions and FindAllocationNotes) are written as raw T-SQL through Database.SqlQueryRaw, because EF Core's translation of ordered string aggregation inside subqueries and groups cannot be relied on. Each SQL text appears in the .cs query file and in its .sql file. listagg is rendered as STRING_AGG ... WITHIN GROUP, which ignores NULL values, as the Hibernate listagg would.",
    "The result types of the raw-SQL queries are [NotMapped] classes (ProductLineDescriptionRow, AllocationNotesRow) in their own entity-role files, so the caller does not register them as entities. It is assumed that SqlQueryRaw accepts a type that is not part of the model.",
    "In FindProductLineDescriptions the descriptions are ordered by LineNumber only, as in the source. Lines of the same product that share a LineNumber across different orders or companies have no defined order, so the concatenated text may differ in order from Hibernate's output while the set of descriptions is the same.",
    "Hibernate's sum over Integer returns Long, so ParentSum is computed as a sum of (long?) values, which yields a nullable bigint. An all-NULL group yields NULL, as in Hibernate.",
    "In FindProductsAtOrAboveLinkSum the sum is taken over (int?) so that EF Core does not wrap it in COALESCE(..., 0). Without this, products with no links would compare against 0 and be wrongly included. The Hibernate query yields NULL for such products, and the comparison excludes them.",
    "The projections return a non-generic IQueryable because anonymous types cannot appear in a public signature. FindProductsAtOrAboveLinkSum returns IQueryable<int> with bare values, as the single-column case allows.",
    "The composite keys of ShopOrderLine and ShopOrderLineAllocation are mapped with [PrimaryKey] and [DatabaseGenerated(None)] on each key property. The IdClass classes OrderLineId and OrderLineAllocationId are dropped: they are not entities and EF Core needs no identity class for a composite key. The nested classes are not translated as public types, so the caller does not register them.",
    "The Java field names are kept as C# property names. The navigation property parent keeps its lower-case name from the input.",
    "The insertable=false and updatable=false settings of ShopDepartment.ParentDepartmentId have no attribute equivalent in EF Core. They are dropped, which has no effect on the read-only queries.",
    "No TypeName is given for the decimal columns, since the precision and scale are not stated in the input. EF Core's default decimal mapping is used.",
    "Identity is set only for ShopCustomer.CustomerId, as the input has GenerationType.IDENTITY. All other keys have no generation.",
    "Name, Sku, ProductName, Description and the non-null Name of departments are non-nullable strings with [Required]. Notes and Descriptions are nullable. The Java Integer columns that are not declared non-null are int? (ParentDepartmentId only).",
    "Each query class is named <QueryName>Query so that it does not clash with its method name. The query files take the implicit usings of the caller and need only using Microsoft.EntityFrameworkCore; for DbContext, EF.Functions and SqlQueryRaw.",
    "The string-LIKE pattern '%e%' is used as in the source, with no escape character. Case sensitivity follows the database collation, which is the same in both systems."
  ]
}
```