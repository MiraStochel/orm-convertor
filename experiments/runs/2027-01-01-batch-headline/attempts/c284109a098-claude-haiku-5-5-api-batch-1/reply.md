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

FILE: FindResultMapper.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection, IEnumerable<int> ids)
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
  "model": "Claude, made by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The seven Java entity classes are translated one to one into C# entity classes in namespace Shop. Each property is named after its column and typed after the column: NOT NULL INT as int, NULL INT as int?, NULL NVARCHAR as string?, NOT NULL NVARCHAR/VARCHAR as string initialised to string.Empty, DATETIME2(3) as DateTime, BIT as bool, DECIMAL(18,4) as decimal. The Java wrapper types Integer and BigDecimal are not carried over where the column is NOT NULL.",
    "The entity classes carry no Dapper or table annotations. Dapper maps by property name with its default settings, and the SQL text carries the schema, so no mapping attribute is needed.",
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produces no query file. Its resultMaps are represented by the entity classes. The resultMap customerOrder is unused by any query.",
    "FindResult returns a projection (CompanyId, OrderId, Lines), as the caller specification requires, so it returns List<dynamic>. The source's resultType ShopOrder would only map CompanyId and OrderId, and Lines would be dropped, so the translation deliberately departs from that source behaviour to follow the caller specification.",
    "The query class is named FindResultMapper, kept from the Java interface name, and the method is named FindResult. The file is named FindResultMapper.query.cs to keep the source file's name with the .cs extension.",
    "The ids parameter is typed IEnumerable<int> so that the caller can pass a list or an array. Dapper expands the list for IN @ids into a parenthesised list of individual parameters.",
    "The MyBatis foreach producing IN (...) with an empty list would yield invalid SQL. Dapper instead expands an empty list into a subquery that returns no rows. The two therefore differ for an empty ids list: MyBatis fails and Dapper returns an empty result. This is an assumption about an input the caller probably does not exercise.",
    "The table names are written as [{{schema}}].[ShopOrderLines] and [{{schema}}].[ShopOrders] with brackets, matching the DDL style. The placeholder is replaced before compilation, so the SQL text is otherwise the same as the source SQL, with the same aliases, join and grouping.",
    "The SQL is kept as a C# raw string literal with no interpolation, so the placeholder text is not altered by the compiler.",
    "The column-to-property mapping relies on Dapper's default case-insensitive name matching. With DefaultTypeMap.MatchNamesWithUnderscores false, the names CompanyId, OrderId and Lines match exactly.",
    "COUNT(*) yields an int column, so Lines is read as int in the dynamic rows.",
    "No using directives beyond System.Data and Dapper are written. System, System.Collections.Generic and System.Linq come from the implicit usings the caller supplies, so List<dynamic>, IEnumerable<int> and ToList() resolve without extra usings.",
    "The query runs with the connection given and no transaction, using the caller's 120-second command timeout. No connection, configuration or repository code is written."
  ]
}
```