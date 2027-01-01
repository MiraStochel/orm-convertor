FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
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
  "model": "Claude, made by Anthropic (exact version not confirmed by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only one query exists in the input: findResult in FindResultMapper.xml. The resultMap elements in ShopMapper.xml define no queries, so they produce no query files; they were used only to determine the entity shapes and column types.",
    "Entity classes use the column types of the database, not the Java types: INT NOT NULL maps to int, NVARCHAR/VARCHAR NOT NULL to string initialized to string.Empty, NULL columns to nullable types (string? for Notes, int? for ParentDepartmentId), BIT to bool, DATETIME2(3) to DateTime, DECIMAL(18,4) to decimal.",
    "Each table-backed entity carries a TableAttribute from System.ComponentModel.DataAnnotations.Schema with Schema = \"{{schema}}\" and the plural table name. Dapper does not read this attribute; it is documentation of the mapping only.",
    "The entity class ShopOrder is not used by the FindResult query, because its result is a projection and the specification requires dynamic rows with the columns CompanyId, OrderId and Lines.",
    "FindResult returns List<dynamic> built from connection.Query(sql).ToList(), with no parameters, as the specification requires.",
    "The SQL is the source text with the table references qualified as [{{schema}}].[Table] and the XML entity &gt;= decoded to >=. The CTE LineCount, its aliases and the join and WHERE logic are unchanged; the source was already valid T-SQL.",
    "The SQL is held in a C# raw string literal constant in the query class; the class is named FindResultQuery, since the input names only the query and its method.",
    "The query class and its method are public static; the file name FindResult.cs follows the query name and ends in .cs.",
    "Dapper's default column matching is used without changes; the dynamic column names match the aliases CompanyId, OrderId and Lines exactly.",
    "Nothing in the translation creates, alters or drops tables; no transaction is begun; the caller supplies the open connection."
  ]
}
```