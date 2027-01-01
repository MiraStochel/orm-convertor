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
    private const string Sql = "SELECT * FROM {{schema}}.ShopOrderLines AS ol WHERE ol.UnitPrice > (SELECT AVG(p.UnitPrice) FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 1)";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int?, primitive int to int, String to string?, BigDecimal to decimal?, boolean to bool, LocalDateTime to DateTime?. The column types are not given; Dapper converts between the database types and these.",
    "Java Integer and String fields are nullable columns; the primitive int fields (ShopOrderLine.Quantity, ShopOrderLineAllocation.AllocatedQuantity) and boolean fields are NOT NULL columns. A NULL in a NOT NULL-assumed int column would fail in Dapper, as it would not load cleanly in the source.",
    "ShopMapper.xml contains only resultMap definitions and no query. Dapper maps columns to properties by name, so the resultMaps (including the <id> elements, which have no Dapper counterpart) need no file; the entity classes carry the mapping. No query file is produced for it.",
    "FindResultMapper.xml has one query, findResult, which becomes the file FindResult.cs with class FindResultQuery and method FindResult(IDbConnection connection). It returns List<ShopOrderLine>, as the source resultType is ShopOrderLine.",
    "The SQL text is kept as in the source, including SELECT *, with the {{schema}} placeholder written in front of ShopOrderLines and ShopProducts. The '&gt;' entity is written as '>'. The query has no parameters, so no anonymous parameter object is passed.",
    "Dapper ignores columns of ShopOrderLines that have no matching property, as MyBatis auto-mapping does for unmapped columns. The entity ShopOrderLine is assumed to have exactly the seven columns the caller reads.",
    "Dapper does not use table annotations, so the entity classes carry none; the tables ShopOrderLines and ShopProducts appear only in the SQL text, with the schema placeholder.",
    "The table-to-entity correspondence is assumed by name (ShopOrderLines to ShopOrderLine); it is not needed by the query, which reads only the entity's properties.",
    "Connection handling, transactions, the command timeout and Dapper settings are left to the caller; the query method configures none of them."
  ]
}
```