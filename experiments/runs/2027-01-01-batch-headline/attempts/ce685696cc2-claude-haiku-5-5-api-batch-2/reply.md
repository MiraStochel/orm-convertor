FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int? CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? ProductId { get; set; }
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
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int? ProductId { get; set; }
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
    public int? DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int? LinkId { get; set; }
    public int? FromProductId { get; set; }
    public int? ToProductId { get; set; }
}
```

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT lc.Lines AS Lines, COUNT_BIG(*) AS Orders
            FROM (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT_BIG(*) AS Lines
                FROM {{schema}}.ShopOrderLines AS ol
                GROUP BY ol.CompanyId, ol.OrderId
            ) AS lc
            WHERE lc.CompanyId > 1
            GROUP BY lc.Lines
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int? and Java int to int; boolean maps to bool; LocalDateTime maps to DateTime; BigDecimal maps to decimal; String maps to string? for nullable columns and to string with an initializer for non-null columns.",
    "Entity classes are plain classes with no table or key attributes, as the role requires; the composite keys of the @IdClass classes are not represented in C#, and the nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are not translated because they are key helpers, not entities with rows of their own.",
    "Table names appear only in the SQL text, written as {{schema}}.<table>, because the entity classes carry no table annotation.",
    "The query class is named FindResultQuery because a member named FindResult cannot share the name of its enclosing type; the method keeps the name FindResult and the file is FindResultQuery.cs.",
    "The JPQL is translated to T-SQL with an inner derived table grouped by CompanyId and OrderId, an outer filter CompanyId > 1, and an outer grouping by Lines with a count of the groups as Orders.",
    "count(ol) over an entity whose primary key columns are never NULL is equivalent to a row count, so it is written as COUNT_BIG(*).",
    "COUNT_BIG is used because Hibernate's count() returns Long, so the bigint result type of the translated query matches the source query's result type.",
    "The FindResult method returns List<dynamic> built from connection.Query<dynamic>(sql).ToList(); the column names are Lines and Orders as the aliases of the SQL text.",
    "The query has no parameters, so its method takes only the connection.",
    "The Hibernate FROM-clause subquery is assumed to be accepted by Hibernate 7.4.5.Final and to have the semantics described above.",
    "No using directives beyond Dapper and System.Data are written, because System, System.Collections.Generic and System.Linq are supplied as implicit usings."
  ]
}
```