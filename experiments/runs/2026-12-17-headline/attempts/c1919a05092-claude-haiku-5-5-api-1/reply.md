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
    public string Name { get; set; } = string.Empty;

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
    public string Description { get; set; } = string.Empty;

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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
    public string Name { get; set; } = string.Empty;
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

public static class FindCustomerLabelsQueries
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQueries
{
    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Descriptions { get; set; }
    }

    private const string Sql = @"SELECT p.ProductId AS ProductId,
       p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.UnitPrice > 20";

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId,
       p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.UnitPrice > 20
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQueries
{
    public static IQueryable FindParentSumByName(DbContext ctx)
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

public static class FindCustomersByLabelQueries
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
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

public static class FindAllocationNotesQueries
{
    public sealed class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }

    private const string Sql = @"SELECT a.CompanyId AS CompanyId,
       a.OrderId AS OrderId,
       a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber";

    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.CompanyId AS CompanyId,
       a.OrderId AS OrderId,
       a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQueries
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        IQueryable<ShopProduct> products = ctx.Set<ShopProduct>();
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        return products
            .Where(p => p.ProductId >= links
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (long?)l.LinkId))
            .Select(p => p.ProductId);
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQueries
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = (c.Name + " (" + c.Notes + ")") ?? c.Name
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written unchanged in every table annotation, mapping attribute and SQL text.",
    "Hibernate renders concat(...) on SQL Server as the + operator, so any NULL argument makes the whole result NULL (no CONCAT null-as-empty behaviour). This affects FindCustomerLabels, FindCustomersByLabel and FindDisplayNames; FindDisplayNames relies on it through coalesce.",
    "Hibernate renders listagg(...) within group (order by ...) on SQL Server as STRING_AGG(...) WITHIN GROUP (ORDER BY ...); NULL values are skipped and an empty group yields NULL.",
    "Hibernate's sum over an Integer attribute returns a Long, so the sums are computed as bigint through (long?) casts. The nullable cast keeps the SQL result NULL for an empty or all-NULL group, and prevents EF Core from coalescing to 0. In FindProductsAtOrAboveLinkSum an empty sum therefore makes the comparison false, as in the source query.",
    "FindProductLineDescriptions and FindAllocationNotes are written as SQL through SqlQueryRaw, because EF Core LINQ cannot express a correlated or grouped STRING_AGG with WITHIN GROUP. Their result classes are nested public classes in the query file, not entity types; they rely on EF Core 8+ support for unmapped SQL query result types. Both SQL texts are kept without a trailing semicolon, so they can be wrapped by EF Core as a subquery.",
    "The ordering of STRING_AGG uses only the ordering the source query specifies (LineNumber, AllocationId). No tie-breaker is added, so rows with equal ordering keys may concatenate in a different order than Hibernate produces; the source query leaves that order undefined.",
    "Query methods return the non-generic IQueryable, because the projections are anonymous types or a single column; the method names equal the query names, and the enclosing static classes are named with a Queries suffix because a member cannot share its enclosing type's name.",
    "The Java entities with @IdClass are mapped with [PrimaryKey] on the class, and their composite key properties keep the names of the Java fields; no separate key class is written.",
    "ShopOrderLine.UnitPrice and ShopProduct.UnitPrice are decimal(18,4); ShopProduct.Sku is varchar(32); ShopProduct.IsDiscontinued maps to bit as bool.",
    "ShopDepartment.ParentDepartmentId is mapped as a writable scalar property shared with the parent navigation (named parent, as in the Java field). The Java insertable=false/updatable=false settings have no data-annotation equivalent and are not reproduced.",
    "The entity classes use non-nullable int for identity and key columns, because the database columns are NOT NULL, while the Java types are Integer.",
    "No Java entity exists for ShopOrders or other tables without a Java class, so no entity is written for them; the foreign keys in the database are not mapped as navigations, except the self-reference of ShopDepartment.",
    "Entity properties keep the Java field names (for example Name, Notes), and the entity files use the namespace Shop from the Java package."
  ]
}
```