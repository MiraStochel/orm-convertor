FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```
FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```
FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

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
```
FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```
FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```
FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```
FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```
FILE: FindResultMapper.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    private const string Sql = """
        WITH LineCount AS (
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.CompanyId, ol.OrderId)
        SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
        FROM [{{schema}}].[ShopOrders] AS o
        JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
        WHERE lc.Lines >= (SELECT MAX(m.Lines) FROM LineCount AS m)
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude, Anthropic large language model (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query in the input is findResult in FindResultMapper.xml; it is translated to one query file, FindResultMapper.cs, with class FindResultMapper and method FindResult, as the namespace Shop.FindResultMapper names it.",
    "FindResult returns List<dynamic> via connection.Query(sql).ToList(), per the stated contract; the resultType ShopOrder of the source is not applied because the query returns a projection.",
    "The SQL text is the source SQL unchanged except that the {{schema}} placeholder is written inside brackets ([{{schema}}].[Table]) and the XML entity &gt;= is written as >=.",
    "ShopMapper.xml contains only resultMap definitions and no query. Its mappings are carried by the entity classes, whose property names equal the column names, so Dapper's default case-insensitive name matching maps the columns; no separate file is produced for it.",
    "Entity property types follow the database columns, not the Java types: NOT NULL INT is int, NULL INT is int?, NOT NULL NVARCHAR/VARCHAR is string initialised to string.Empty, NULL NVARCHAR is string?, DATETIME2 is DateTime, BIT is bool, DECIMAL(18,4) is decimal.",
    "Each entity class is created for every Java class in the input, including ShopOrderLine and ShopOrderLineAllocation, which no query reads, so that the resultMaps have a target type.",
    "The ordering of the rows is not defined by the query and is not compared by the caller, so no ORDER BY is added.",
    "The CTE LineCount is referenced both in the join and in the scalar subquery, as the source does; SQL Server accepts this within the outer statement."
  ]
}
```