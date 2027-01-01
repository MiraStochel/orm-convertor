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
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,2)")]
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

    [Column("UnitPrice", TypeName = "decimal(18,2)")]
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

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQueries
{
    private const string Sql = """
        SELECT c.CustomerId AS CustomerId,
               c.Name + N' (' + c.Notes + N')' AS Label
        FROM {{schema}}.ShopCustomers AS c
        """;

    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
    }

    public sealed class Row
    {
        public int CustomerId { get; set; }

        public string? Label { get; set; }
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId,
       c.Name + N' (' + c.Notes + N')' AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQueries
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId,
               p.ProductName AS ProductName,
               (SELECT STRING_AGG(ol.Description, N'; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
                FROM {{schema}}.ShopOrderLines AS ol
                WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
        FROM {{schema}}.ShopProducts AS p
        WHERE p.UnitPrice > 20
        """;

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
SELECT p.ProductId AS ProductId,
       p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, N'; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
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
            .Select(g => new { Name = g.Key, ParentSum = g.Sum(d => (long?)d.ParentDepartmentId) });
    }
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQueries
{
    private const string Sql = """
        SELECT c.CustomerId AS CustomerId,
               c.Name AS Name
        FROM {{schema}}.ShopCustomers AS c
        WHERE (c.Name + N' ' + c.Notes) LIKE N'%e%'
        """;

    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
SELECT c.CustomerId AS CustomerId,
       c.Name AS Name
FROM {{schema}}.ShopCustomers AS c
WHERE (c.Name + N' ' + c.Notes) LIKE N'%e%'
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQueries
{
    private const string Sql = """
        SELECT a.CompanyId AS CompanyId,
               a.OrderId AS OrderId,
               a.LineNumber AS LineNumber,
               STRING_AGG(a.Notes, N'; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
        FROM {{schema}}.ShopOrderLineAllocations AS a
        GROUP BY a.CompanyId, a.OrderId, a.LineNumber
        """;

    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
SELECT a.CompanyId AS CompanyId,
       a.OrderId AS OrderId,
       a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, N'; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM {{schema}}.ShopOrderLineAllocations AS a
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
        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (long?)l.LinkId))
            .Select(p => new { p.ProductId });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQueries
{
    private const string Sql = """
        SELECT c.CustomerId AS CustomerId,
               COALESCE(c.Name + N' (' + c.Notes + N')', c.Name) AS DisplayName
        FROM {{schema}}.ShopCustomers AS c
        """;

    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
SELECT c.CustomerId AS CustomerId,
       COALESCE(c.Name + N' (' + c.Notes + N')', c.Name) AS DisplayName
FROM {{schema}}.ShopCustomers AS c
```

REPORT:

```json
{
  "model": "Claude, an AI model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate renders the HQL concat() on SQL Server with the + operator, so a NULL Notes makes the concatenation NULL (CONCAT_NULL_YIELDS_NULL is on). The SQL queries use + to reproduce this; if Hibernate renders CONCAT(), the Label, DisplayName and FindCustomersByLabel results differ for NULL Notes.",
    "Hibernate renders listagg(...) within group (...) as STRING_AGG(...) WITHIN GROUP (...) on SQL Server; NULL values are skipped and an empty group gives NULL.",
    "Hibernate's sum() over Integer returns Long, so ParentSum is translated as (long?) and produces a nullable bigint.",
    "Queries involving concat or listagg are written as raw SQL via Database.SqlQueryRaw with a nested public Row class in the query file; the same SQL text is in the matching .sql file. Row classes are nested so they are not top-level public classes and are not registered as entities.",
    "Queries without concat or listagg (FindParentSumByName, FindProductsAtOrAboveLinkSum) are written in LINQ. Sum is cast to long? so EF Core does not wrap it in COALESCE; this keeps a scalar subquery over no rows NULL, so the comparison excludes the row, as in the source.",
    "Each query method returns the non-generic IQueryable, as the projections have anonymous or nested types that cannot be named in the signature.",
    "The composite keys of ShopOrderLine and ShopOrderLineAllocation are declared with [PrimaryKey]; the Java @IdClass and its nested OrderLineId and OrderLineAllocationId classes are dropped because EF Core does not need them.",
    "ShopDepartment.ParentDepartmentId is a scalar property that shares its column with the parent navigation, which is mapped through [ForeignKey]. Neither is marked as non-insertable because the queries only read.",
    "CustomerId is IDENTITY; the other primary keys are DatabaseGenerated None, matching the Java mappings which have no generation strategy.",
    "Java primitive fields (int, boolean) map to non-nullable C# types; Java Integer primary and foreign keys map to int, assuming the database columns are NOT NULL. Nullable Java String fields map to string?; nullable=false strings map to non-nullable string with [Required].",
    "decimal columns are given TypeName decimal(18,2), because the real precision is not known; this affects only the model, not the values read.",
    "Table and schema names follow the input with {{schema}} as the schema in every attribute and SQL text.",
    "In FindProductLineDescriptions the STRING_AGG order is by LineNumber only, as in the source; LineNumber is unique only within (CompanyId, OrderId), so rows with equal LineNumber across orders may come in any order, in the source too."
  ]
}
```