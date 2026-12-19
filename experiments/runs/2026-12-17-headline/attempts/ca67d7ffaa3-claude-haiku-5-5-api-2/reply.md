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

FILE: FindListAggregationOverACorrelatedSubquery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindListAggregationOverACorrelatedSubqueryMapper
{
    public static List<dynamic> FindListAggregationOverACorrelatedSubquery(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
            FROM {{schema}}.ShopProducts AS p
            WHERE p.UnitPrice > 20
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not confirmed by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is findListAggregationOverACorrelatedSubquery in FindListAggregationOverACorrelatedSubqueryMapper.xml; it is translated to one query file.",
    "ShopMapper.xml contains only resultMaps and no queries, so it yields no query file; its resultMaps are reflected only in the entity classes.",
    "Each Java entity becomes a C# entity class with the same name and property names. Types follow the column definitions: NOT NULL INT becomes int, NULL INT becomes int?, NULL NVARCHAR becomes string?, NOT NULL NVARCHAR/VARCHAR becomes string, DECIMAL becomes decimal, DATETIME2 becomes DateTime, BIT becomes bool. Non-nullable strings are initialised to string.Empty to avoid nullable warnings.",
    "The Java Integer and int fields are not used as the type source; the database column nullability is, since the tables are the reference.",
    "The entity classes carry no table or mapping attributes, because Dapper core needs none when column names equal property names and no extra package may be referenced.",
    "The source query's resultType is ShopProduct, but the query returns Descriptions, which ShopProduct lacks. As the specification requires a projection, the method returns List<dynamic> with the columns ProductId, ProductName and Descriptions.",
    "The static class is named FindListAggregationOverACorrelatedSubqueryMapper, because a class and a method cannot share a name in C#. The file is named FindListAggregationOverACorrelatedSubquery.cs.",
    "The SQL text is kept as in the source, with the XML entity &gt; replaced by >, and the schema placeholder {{schema}} written in front of the table names. It is a raw string literal, so no escaping is needed.",
    "The query has no parameters, so the method takes only the connection. It uses Dapper's buffered Query<dynamic> and returns a list. The method neither opens nor closes the connection.",
    "STRING_AGG ordering is by LineNumber only. Where the same product has lines with equal LineNumber in different orders, the order of the concatenated Descriptions is undefined, as in the source. This was not changed.",
    "The Java package Shop is used as the C# namespace Shop."
  ]
}
```