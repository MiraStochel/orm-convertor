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

FILE: FindCollectionParameterOverAnIntermediateResultMapper.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCollectionParameterOverAnIntermediateResultMapper
{
    public static List<dynamic> FindCollectionParameterOverAnIntermediateResult(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            WITH LineCount AS (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.ProductId IN @ids
                GROUP BY ol.CompanyId, ol.OrderId)
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
            FROM [{{schema}}].[ShopOrders] AS o
            JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
            """;

        return connection.Query<dynamic>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version identifier not available to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written in bracketed form, [{{schema}}].[Table], in the SQL text, as the DDL in the message does; it is replaced before compilation.",
    "The entity classes are derived from the columns of the database tables, not from the Java types: INT NOT NULL maps to int, INT NULL to int?, NVARCHAR/VARCHAR NOT NULL to string initialised to string.Empty, NVARCHAR NULL to string?, DECIMAL(18,4) to decimal, DATETIME2(3) to DateTime, BIT to bool.",
    "The entity property names equal the column names, which are also the property names of the Java classes and the property names of the resultMap elements in ShopMapper.xml.",
    "ShopMapper.xml contains only resultMap definitions and no queries. Its resultMaps are translated into the entity classes, because Dapper maps columns to properties by name and needs no mapping file; no query file is produced from it.",
    "Entity classes carry no Dapper or table attributes, because Dapper needs no table annotation and the SQL text carries the schema.",
    "The Java interface name FindCollectionParameterOverAnIntermediateResultMapper is kept as the name of the static query class; the query file is named FindCollectionParameterOverAnIntermediateResultMapper.query.cs, keeping the .query infix of the source file name and ending in .cs.",
    "The ids parameter is a List<int>, the C# form of the Java List<Integer>. The IN clause uses Dapper list expansion (IN @ids), which Dapper renders with its own parentheses.",
    "An empty ids list is not supported. MyBatis would produce the invalid SQL IN (); Dapper produces IN (NULL), which returns no rows. The caller is assumed never to pass an empty list.",
    "The query returns a projection, so the method returns List<dynamic>; the rows are DapperRow objects whose columns are CompanyId, OrderId and Lines, as the SQL aliases name them.",
    "The Dapper query runs with the connection as given, with no transaction, command timeout or other options, matching the MyBatis default behaviour of executing on the caller's connection.",
    "The raw string literal in the query method is a compile-time constant, so it is declared as const string; the {{schema}} placeholder is plain text inside it and is not interpolated.",
    "The ShopOrder entity is used only as the entity for the projection's source table and is not returned by the query; it is kept because it is a translated input class."
  ]
}
```