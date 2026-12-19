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

FILE: FindBestRowPerGroup.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindBestRowPerGroupMapper
{
    private const string Sql = """
        WITH Ranked AS (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                   ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
            FROM {{schema}}.ShopOrderLines AS ol)
        SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
        FROM Ranked AS r
        WHERE r.RowNumber = 1
        """;

    public static List<dynamic> FindBestRowPerGroup(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no queries, so it yields no query file; Dapper maps result columns to entity properties by name, so the resultMaps need no translation. Entity files were produced for all seven Java classes.",
    "The only query is findBestRowPerGroup from FindBestRowPerGroupMapper.xml. Its SQL text is kept unchanged except that {{schema}} prefixes the table, and the table name ShopOrderLines is kept as written in the source even though the entity class is ShopOrderLine.",
    "The method is named FindBestRowPerGroup and takes only the IDbConnection, as the task specifies. It returns List<dynamic>, built with Query<dynamic> and ToList(), and the column names come from the SQL aliases ProductId, LineNumber and Quantity.",
    "The static class is named FindBestRowPerGroupMapper, matching the source mapper name, and the query file is named FindBestRowPerGroup.cs.",
    "Java Integer maps to int? and String to string?, reflecting that Java reference types are nullable; primitive int and boolean map to int and bool; BigDecimal maps to decimal?; LocalDateTime maps to DateTime?. Column nullability in the database is assumed to match these choices.",
    "The SQL is passed to Dapper with an empty anonymous parameter object, since the query has no parameters.",
    "Rows with equal ProductId, Quantity and LineNumber (possible across different orders or companies, since the ROW_NUMBER partition and ordering do not include OrderId or CompanyId) make the chosen row nondeterministic in both the MyBatis source and the Dapper translation; the SQL is kept identical so the behaviour is the same.",
    "The connection is assumed to be open when passed in, and the query runs on the caller's connection with no transaction handling added.",
    "No using directives beyond Dapper and System.Data were added; System, System.Collections.Generic and System.Linq come from the implicit usings the task names."
  ]
}
```