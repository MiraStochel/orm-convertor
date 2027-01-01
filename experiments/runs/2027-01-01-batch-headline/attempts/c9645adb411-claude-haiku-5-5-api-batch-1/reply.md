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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            WITH Ranked AS (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
                FROM {{schema}}.ShopOrderLines AS ol)
            SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
            FROM Ranked AS r
            WHERE r.RowNumber = 1
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no queries, so it yields no query file. Its mappings are carried by the entity classes' property names and types and by Dapper's default name matching; no configuration is produced.",
    "Only findResult is a query. Its SQL is kept verbatim in a raw string literal with {{schema}} left in place, and it is run with connection.Query(sql) because it has no parameters.",
    "findResult returns List<dynamic>, following the caller's specification for a projection. The rows carry the aliases ProductId, LineNumber and Quantity.",
    "The ROW_NUMBER ordering is ORDER BY Quantity DESC, LineNumber ASC. LineNumber is not unique across orders (the key is CompanyId, OrderId, LineNumber), so ties on the same product, quantity and line number in different orders are resolved arbitrarily by both the source and the translation. The SQL was not changed, so that behavior is preserved as written.",
    "The table referenced by the SQL, {{schema}}.ShopOrderLines, is taken from the SQL text. Only the ShopOrderLine entity is annotated with a Table attribute (name ShopOrderLines, schema {{schema}}), since no other table name appears in the input. Dapper ignores the attribute.",
    "Java Integer is mapped to int?, String to string?, LocalDateTime to DateTime?, and BigDecimal to decimal?, so that NULL column values can be read. Java primitives int and boolean are mapped to int and bool, which keeps them non-nullable as in the source. The SQL Server column types and nullability are not given in the input, so these choices are assumptions.",
    "Entity property names equal the Java field names, which equal the column names in the resultMaps, so Dapper maps them without MatchNamesWithUnderscores or any type handler.",
    "The entity classes have no Dapper-specific attributes, and the query files reference only Dapper and System.Data, plus the implicit System.Linq needed for ToList(); implicit usings are not repeated in the files.",
    "The Java package Shop becomes the file-scoped namespace Shop in all files."
  ]
}
```