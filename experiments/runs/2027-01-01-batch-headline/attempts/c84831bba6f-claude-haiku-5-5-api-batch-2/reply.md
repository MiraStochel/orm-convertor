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

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    private const string FindResultSql = "SELECT * FROM {{schema}}.ShopProducts AS p WHERE p.ProductName LIKE 'W%'";

    public static List<ShopProduct> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(FindResultSql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMaps and no query, so it yields no CSharpQuery file. Dapper maps result columns to entity properties by name, which makes the resultMaps unnecessary; their id/result pairs correspond to the entity properties as written.",
    "The only query is findResult in FindResultMapper.xml. Its method is FindResult in the static class FindResultMapper, in file FindResultMapper.cs, returning List<ShopProduct>.",
    "The SQL text is kept verbatim with {{schema}} as the schema of ShopProducts. The LIKE 'W%' comparison is case-insensitive under the stated collation, as it is in MyBatis, so the same rows are returned.",
    "SELECT * may return columns that have no property in ShopProduct. Dapper ignores unmatched columns, and it matches names case-insensitively, so column order does not matter.",
    "Java wrapper types (Integer, String, BigDecimal, LocalDateTime) map to nullable C# types (int?, string?, decimal?, DateTime?). Java primitives map to non-nullable types (int, bool).",
    "IsDiscontinued, IsCancelled, Quantity and AllocatedQuantity are assumed to be NOT NULL columns. If a NULL reached a non-nullable bool or int, MyBatis would silently leave the primitive's default, while Dapper throws, so the behaviour would differ.",
    "The Java fields are private with no accessors, so the C# properties are named exactly after the Java fields and typed after them, with public getters and setters.",
    "Each entity class is translated into its own file in namespace Shop, and no table, schema or mapping attributes are used, because Dapper needs none and the schema is already written into the SQL text.",
    "The query takes no parameters, so Query is called with the SQL text alone. Results are returned as a list and are buffered by Dapper's default behaviour.",
    "No using directive is written for the implicit usings System, System.Collections.Generic and System.Linq. The ToList() call relies on the implicit System.Linq."
  ]
}
```