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
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
    public string ProductName { get; set; } = null!;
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
```

FILE: FindResult.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT g.Lines AS Lines, COUNT(*) AS Orders
            FROM (
                SELECT ol.CompanyId, ol.OrderId, COUNT(*) AS Lines
                FROM {{schema}}.ShopOrderLines AS ol
                GROUP BY ol.CompanyId, ol.OrderId
            ) AS g
            WHERE g.CompanyId > 1
            GROUP BY g.Lines;
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated to one entity file holding all seven entity classes, with the same namespace Shop and the same class and property names.",
    "The [Table] attributes are kept with Schema = \"{{schema}}\"; Dapper does not read them.",
    "The EF-specific [PrimaryKey] attribute is dropped because it is not in the BCL and Dapper does not use it; composite keys are therefore not marked in the entities.",
    "[Key] is kept on the single-key classes (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink), as in the input.",
    "Non-nullable reference-type properties are initialised with null! to avoid nullable warnings; this does not change the mapped types.",
    "The query class is named FindResultQuery, because the method FindResult cannot share the name of its class; the method is public static List<dynamic> FindResult(IDbConnection connection).",
    "The source query has no parameters, so the method takes only the connection and passes no parameter object to Dapper.",
    "The EF query is translated to a derived table that groups ShopOrderLines by CompanyId and OrderId, counts lines per order, filters CompanyId > 1 (a grouping key, so filtering before or after the grouping gives the same rows), and then groups by the line count with COUNT(*) as Orders.",
    "The columns Lines and Orders are INT results of COUNT(*), as EF would return them; the row order is not compared, so no ORDER BY is added.",
    "The SQL is written with a C# raw string literal, and {{schema}} appears in the SQL text as required."
  ]
}
```