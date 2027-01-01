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
    public string Description { get; set; } = string.Empty;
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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT g.Lines, COUNT(*) AS Orders
            FROM (
                SELECT ol.CompanyId, ol.OrderId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol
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
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are in one file, Shop.cs, with the Table attribute on each class and the schema written as {{schema}}.",
    "Key attributes are kept on the single-column keys only; composite keys get no attribute, since Dapper does not use these attributes and the input's PrimaryKey attribute belongs to EF Core.",
    "Non-nullable string properties are initialised to string.Empty so that the nullable build produces no warnings.",
    "The query class is named FindResultQuery; the method is FindResult, as the caller requires, and the file keeps the input's name FindResult.query.cs.",
    "The query has no parameters, so it is run without an anonymous parameter object.",
    "The SQL is a derived table: the inner GROUP BY on CompanyId and OrderId counts lines per order; the outer WHERE on CompanyId > 1 applies to that grouped result, as in the LINQ; the outer GROUP BY on Lines counts orders per line count.",
    "Lines and Orders are both COUNT results, so they are int columns; the dynamic rows carry these names.",
    "The schema placeholder in the SQL text is written inside square brackets, which is valid for any plain schema name.",
    "The row order is not compared, so no ORDER BY is added.",
    "The source EF query uses no tracking and no projection to entities, so the Dapper query returns dynamic rows rather than entity classes."
  ]
}
```