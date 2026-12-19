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

    [Required]
    public string Name { get; set; } = null!;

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

    [Required]
    public string Description { get; set; } = null!;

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

    [Required]
    public string ProductName { get; set; } = null!;

    [Required]
    public string Sku { get; set; } = null!;

    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}

[NotMapped]
public class RecursiveWalkProduct
{
    public int ProductId { get; set; }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRecursiveWalkOfACyclicGraphQuery
{
    private const string Sql = """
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
        """;

    public static IQueryable<RecursiveWalkProduct> FindRecursiveWalkOfACyclicGraph(DbContext ctx)
        => ctx.Database.SqlQueryRaw<RecursiveWalkProduct>(Sql);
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
  "model": "Claude (Anthropic model; exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table names of the entities other than ShopProductLink are the plural names ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts and ShopDepartments, following the spelling ShopProductLinks used in the SQL. Only ShopProductLinks is used by the query.",
    "The class ShopProductLink is mapped to the table ShopProductLinks, because the SQL text names that table.",
    "The keys are taken from the input: a single [Key] for the classes with one identifier, and [PrimaryKey] over the composite key for ShopOrder, ShopOrderLine and ShopOrderLineAllocation. No DatabaseGenerated attribute is written, so the EF Core convention applies.",
    "Column names equal property names, and column nullability equals the nullability of the C# types: string is NOT NULL, string? and int? are nullable. Non-nullable strings get [Required] and an initializer of null! to compile without warnings. Column types and precision are not specified, because the input gives none.",
    "No navigation properties and no foreign-key configuration are written, since the query does not use them.",
    "The result class RecursiveWalkProduct is placed in Shop.cs and marked [NotMapped], so the caller does not register it as an entity type. The method returns IQueryable<RecursiveWalkProduct>, which is a class carrying the member ProductId.",
    "The query class is named FindRecursiveWalkOfACyclicGraphQuery, because a class cannot have the same name as its method (CS0542). The method keeps the name FindRecursiveWalkOfACyclicGraph.",
    "The SQL is embedded verbatim, with {{schema}} kept in the text, and is run through Database.SqlQueryRaw. Risk: EF Core wraps raw SQL in a derived table, as SELECT ... FROM (sql) AS s. SQL Server does not allow a WITH clause or an OPTION clause inside a derived table, so this query may fail at run time with the statement as written. I did not verify this, because I cannot run code. If it fails, the caller must run the statement in a form SQL Server accepts, and the MAXRECURSION 10 limit must be kept, because removing it changes the error behaviour.",
    "No tools, sources or context were used to produce this translation."
  ]
}
```