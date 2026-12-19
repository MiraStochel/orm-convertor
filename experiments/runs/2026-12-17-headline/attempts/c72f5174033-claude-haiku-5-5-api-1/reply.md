FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    [Key, Column(Order = 3)]
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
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

FILE: FindProjection.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProjectionQuery
{
    public static List<dynamic> FindProjection(IDbConnection connection)
    {
        const string sql = "SELECT [ol].[Description] AS [Text], [ol].[Quantity] AS [Qty] FROM [{{schema}}].[ShopOrderLines] AS [ol]";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema of every table, in the Table attributes and in the SQL text, and is left unreplaced.",
    "Entity classes are kept in one file, Shop.cs, which takes the name of the input file.",
    "Entity Framework attributes ([PrimaryKey] from Microsoft.EntityFrameworkCore) and the EF using directive are dropped, because EF is not available. The Table attributes from System.ComponentModel.DataAnnotations.Schema are kept as mapping documentation; Dapper does not read them.",
    "Composite primary keys are marked with [Key] and [Column(Order = n)] in the key order of the source PrimaryKey attribute, so the key columns stay documented.",
    "Column names match property names, so Dapper maps the columns without extra configuration.",
    "Non-nullable string properties are initialized to string.Empty so that nullable reference types compile without warnings. Nullable columns (Notes, ParentDepartmentId) keep string? and int?.",
    "Column types follow the SQL types: INT as int, NVARCHAR and VARCHAR as string, DECIMAL(18,4) as decimal, DATETIME2(3) as DateTime, BIT as bool.",
    "The projection query is translated to SELECT [ol].[Description] AS [Text], [ol].[Quantity] AS [Qty] FROM [{{schema}}].[ShopOrderLines] AS [ol], with no filter and no ordering, because the source has neither and the order of rows is not compared.",
    "The query method returns List<dynamic> from connection.Query<dynamic>(sql).ToList(), so the rows are buffered and carry the Text and Qty columns.",
    "The query class is named FindProjectionQuery, because a static class cannot share its name with its member method FindProjection.",
    "The source method Query() in FindProjection.query.cs is not carried over as a separate method; its single query is translated into FindProjection.",
    "The query file is named FindProjection.query.cs, following the input file name, and ends in .cs as required."
  ]
}
```