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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopProduct> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            WHERE p.ProductName LIKE 'W%'
            """;
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer, BigDecimal, String and LocalDateTime map to nullable C# types (int?, decimal?, string?, DateTime?), since the input gives no NOT NULL information; Java int and boolean map to non-nullable int and bool, assuming the columns are NOT NULL.",
    "LocalDateTime is mapped to DateTime? because the source gives no column type; no query in this input reads it.",
    "The source query uses SELECT *; the translation names the five columns of ShopProduct explicitly. Both return the same rows and the same mapped values, since the entity has no other properties and Dapper maps by name.",
    "The column names of table ShopProducts equal the property names of ShopProduct, as the source resultMap implies.",
    "The LIKE 'W%' predicate is kept as written; its case-insensitivity comes from the database collation SQL_Latin1_General_CP1_CI_AS, which is the same in both versions.",
    "ShopMapper.xml contains only resultMap definitions and no statements, so it produces no query file; its resultMaps are represented by the entity classes, which have the properties of the Java classes.",
    "The query class is named FindResultQuery, since the file is FindResult.cs and the method is FindResult; the method takes only the connection because the source query has no parameters.",
    "The entity classes carry no Dapper or table attributes, because the input gives no column types or constraints and Dapper maps by property name with the default settings.",
    "The table is referenced as {{schema}}.ShopProducts in the SQL text, with {{schema}} left for the caller to replace."
  ]
}
```