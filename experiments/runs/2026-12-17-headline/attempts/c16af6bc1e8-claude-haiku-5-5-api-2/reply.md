FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int? CustomerId { get; set; }
    public string? Name { get; set; }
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
    public DateTime? PlacedAt { get; set; }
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
    public string? Description { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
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
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
    public decimal? UnitPrice { get; set; }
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
    public string? Name { get; set; }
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

FILE: FindListAggregationOverACorrelatedSubquery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindListAggregationOverACorrelatedSubqueryQuery
{
    public static List<dynamic> FindListAggregationOverACorrelatedSubquery(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
            FROM {{schema}}.ShopProducts AS p
            WHERE p.UnitPrice > 20
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only table names stated in the input are ShopProducts and ShopOrderLines, both written in the query SQL with the schema placeholder. The entity classes are plain classes without table annotations, because the table names of the other entities are not stated.",
    "Nullability of the entity properties mirrors the Java types: Integer, String, LocalDateTime and BigDecimal become nullable C# types (int?, string?, DateTime?, decimal?); int and boolean become int and bool.",
    "The ShopMapper.xml resultMaps (including their id elements for composite keys) have no Dapper counterpart and are not translated into separate files. Dapper maps by column name, and the entity classes carry the same property names as the resultMap properties.",
    "The query FindListAggregationOverACorrelatedSubquery uses resultType ShopProduct in MyBatis, but Descriptions is not a property of ShopProduct, so MyBatis would drop that column. The translation follows the task's specification and returns a List<dynamic> with the columns ProductId, ProductName and Descriptions.",
    "The SQL is copied from the mapper with the XML entity &gt; decoded to >, and {{schema}} is kept as the placeholder in the SQL text, to be replaced before compilation.",
    "The query has no parameters, so Dapper is called with an empty anonymous parameter object.",
    "The query class is named FindListAggregationOverACorrelatedSubqueryQuery, because the public method takes the name of the source query.",
    "The Descriptions value is produced by STRING_AGG over T-SQL, which skips NULL descriptions; no other transformation of the rows is applied, so the rows should match the MyBatis result over the same data."
  ]
}
```