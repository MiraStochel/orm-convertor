FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = default!;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = default!;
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
    public string ProductName { get; set; } = default!;
    public string Sku { get; set; } = default!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = default!;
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

FILE: FindRecursiveWalkOfACyclicGraph.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRecursiveWalkOfACyclicGraphQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
    }

    private const string Sql = @"WITH Walk AS (
    SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM {{schema}}.ShopProductLinks AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ','
    FROM Walk AS w
    JOIN {{schema}}.ShopProductLinks AS n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)";

    public static IQueryable<Row> FindRecursiveWalkOfACyclicGraph(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
    }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM {{schema}}.ShopProductLinks AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ','
    FROM Walk AS w
    JOIN {{schema}}.ShopProductLinks AS n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version string not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are not given by the input except ShopProductLinks, which the SQL uses. The other tables are assumed to be the plural of their class names: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments. All use the schema placeholder {{schema}}.",
    "Key columns are inferred from the class properties: a single [Key] for CustomerId, ProductId, DepartmentId and LinkId, and a composite [PrimaryKey] for ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). The input says nothing about identity or computed columns, so no [DatabaseGenerated] attribute is written; this does not affect reads.",
    "Non-nullable string and decimal properties get no extra attributes, so EF Core's default mappings apply (nvarchar(max) for strings, decimal(18,2) for decimals). The real column types and precisions are unknown.",
    "The entity classes are kept in one file, Shop.cs, which carries all the usings its attributes need.",
    "The recursive query is a raw SQL statement, because LINQ cannot express its recursive CTE, its path-based cycle check or its OPTION (MAXRECURSION 10) hint. It is run with Database.SqlQueryRaw<Row>. The SQL text is embedded in the C# file as a constant and is also given as the .sql file, identical except for the placeholder.",
    "Row is a public nested class inside the static query class, not a top-level class, so it is not an entity file class and the caller does not register it. Its only member is ProductId.",
    "Risk, not verified: EF Core wraps SqlQueryRaw SQL as a derived table. SQL Server does not accept a WITH clause or an OPTION clause inside a derived table, so the query may fail at execution. I could not run it to check. If it fails, the query has to be run in a different way that keeps the SQL as a top-level statement.",
    "DISTINCT and the ProductId column alias are kept as in the source, so the translated query returns the same rows (order not compared).",
    "The entity classes and the query file use only the namespace Shop, as the input does."
  ]
}
```