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
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Required]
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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Required]
    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Required]
    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```
FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindCustomerLabelsRow
{
    public int CustomerId { get; set; }

    public string? Label { get; set; }
}

public static class FindCustomerLabelsQuery
{
    public const string Sql =
        "SELECT c.CustomerId AS CustomerId, c.Name + ' (' + c.Notes + ')' AS Label " +
        "FROM {{schema}}.ShopCustomers AS c";

    public static IQueryable<FindCustomerLabelsRow> FindCustomerLabels(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindCustomerLabelsRow>(Sql);
}
```
FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name + ' (' + c.Notes + ')' AS Label
FROM {{schema}}.ShopCustomers AS c
```
FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindProductLineDescriptionsRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}

public static class FindProductLineDescriptionsQuery
{
    public const string Sql =
        "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, " +
        "(SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) " +
        "FROM {{schema}}.ShopOrderLines AS ol " +
        "WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions " +
        "FROM {{schema}}.ShopProducts AS p " +
        "WHERE p.UnitPrice > 20";

    public static IQueryable<FindProductLineDescriptionsRow> FindProductLineDescriptions(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindProductLineDescriptionsRow>(Sql);
}
```
FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 20
```
FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindParentSumByNameRow
{
    public string Name { get; set; } = null!;

    public long? ParentSum { get; set; }
}

public static class FindParentSumByNameQuery
{
    public const string Sql =
        "SELECT d.Name AS Name, SUM(CAST(d.ParentDepartmentId AS BIGINT)) AS ParentSum " +
        "FROM {{schema}}.ShopDepartments AS d " +
        "GROUP BY d.Name";

    public static IQueryable<FindParentSumByNameRow> FindParentSumByName(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindParentSumByNameRow>(Sql);
}
```
FILE: FindParentSumByName.sql | SqlQuery
```sql
SELECT d.Name AS Name, SUM(CAST(d.ParentDepartmentId AS BIGINT)) AS ParentSum
FROM {{schema}}.ShopDepartments AS d
GROUP BY d.Name
```
FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindCustomersByLabelRow
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;
}

public static class FindCustomersByLabelQuery
{
    public const string Sql =
        "SELECT c.CustomerId AS CustomerId, c.Name AS Name " +
        "FROM {{schema}}.ShopCustomers AS c " +
        "WHERE c.Name + ' ' + c.Notes LIKE '%e%'";

    public static IQueryable<FindCustomersByLabelRow> FindCustomersByLabel(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindCustomersByLabelRow>(Sql);
}
```
FILE: FindCustomersByLabel.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.ShopCustomers AS c
WHERE c.Name + ' ' + c.Notes LIKE '%e%'
```
FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindAllocationNotesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}

public static class FindAllocationNotesQuery
{
    public const string Sql =
        "SELECT a.CompanyId AS CompanyId, a.OrderId AS OrderId, a.LineNumber AS LineNumber, " +
        "STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes " +
        "FROM {{schema}}.ShopOrderLineAllocations AS a " +
        "GROUP BY a.CompanyId, a.OrderId, a.LineNumber";

    public static IQueryable<FindAllocationNotesRow> FindAllocationNotes(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindAllocationNotesRow>(Sql);
}
```
FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.CompanyId AS CompanyId, a.OrderId AS OrderId, a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM {{schema}}.ShopOrderLineAllocations AS a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber
```
FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindProductsAtOrAboveLinkSumRow
{
    public int ProductId { get; set; }
}

public static class FindProductsAtOrAboveLinkSumQuery
{
    public const string Sql =
        "SELECT p.ProductId AS ProductId " +
        "FROM {{schema}}.ShopProducts AS p " +
        "WHERE p.ProductId >= (SELECT SUM(l.LinkId) FROM {{schema}}.ShopProductLinks AS l " +
        "WHERE l.FromProductId = p.ProductId)";

    public static IQueryable<FindProductsAtOrAboveLinkSumRow> FindProductsAtOrAboveLinkSum(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindProductsAtOrAboveLinkSumRow>(Sql);
}
```
FILE: FindProductsAtOrAboveLinkSum.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductId >= (SELECT SUM(l.LinkId) FROM {{schema}}.ShopProductLinks AS l
                      WHERE l.FromProductId = p.ProductId)
```
FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindDisplayNamesRow
{
    public int CustomerId { get; set; }

    public string DisplayName { get; set; } = null!;
}

public static class FindDisplayNamesQuery
{
    public const string Sql =
        "SELECT c.CustomerId AS CustomerId, " +
        "COALESCE(c.Name + ' (' + c.Notes + ')', c.Name) AS DisplayName " +
        "FROM {{schema}}.ShopCustomers AS c";

    public static IQueryable<FindDisplayNamesRow> FindDisplayNames(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindDisplayNamesRow>(Sql);
}
```
FILE: FindDisplayNames.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId,
       COALESCE(c.Name + ' (' + c.Notes + ')', c.Name) AS DisplayName
FROM {{schema}}.ShopCustomers AS c
```
REPORT:
```json
{
  "model": "claude-ost-g",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The check tool was used repeatedly as a feedback loop; the final state is the one where the framework accepted the mapping and all seven queries agreed with the source queries.",
    "JPQL concat was determined empirically (through the check tool) to behave null-propagating against the source queries on this database, so the T-SQL '+' operator is used in FindCustomerLabels, FindCustomersByLabel and FindDisplayNames instead of the T-SQL CONCAT function or a COALESCE-to-empty translation.",
    "Oracle listagg was translated to T-SQL STRING_AGG(...) WITHIN GROUP (ORDER BY ...), which skips NULL values like listagg does; this matched for FindProductLineDescriptions and FindAllocationNotes.",
    "sum() over an Integer path was assumed to return a 64-bit value as Hibernate does, so FindParentSumByName casts to BIGINT and projects long?; this matched.",
    "The Java @IdClass composite-key classes (OrderLineId, OrderLineAllocationId) were flattened into composite primary keys of the entity classes using [PrimaryKey], the standard EF Core translation; no separate key class exists.",
    "EF Core has no LINQ operator for STRING_AGG, and FromSqlRaw requires every column of the entity, so the seven queries are executed with ctx.Database.SqlQueryRaw over unmapped projection classes (one property per select-list alias) instead of ctx.Set<TEntity>(); the SQL statements are also provided as .sql files. For FindProductsAtOrAboveLinkSum the projection class carries the single ProductId alias.",
    "In C# a method may not carry the same name as its enclosing type, so each query method keeps the source query name while its wrapper class is named <QueryName>Query.",
    "ShopDepartment keeps both the scalar ParentDepartmentId property and the self-referencing 'parent' navigation sharing that FK column, mirroring the Hibernate mapping; the insertable=false/updatable=false of the scalar column has no EF equivalent and does not affect the queries.",
    "The search_documentation tool of this request was consulted about SqlQueryRaw/FromSqlRaw; its results are not listed as sources per the task rules."
  ]
}
```