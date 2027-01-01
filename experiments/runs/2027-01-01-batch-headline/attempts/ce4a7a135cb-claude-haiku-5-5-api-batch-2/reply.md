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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrder> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM {{schema}}.ShopOrders
            WHERE PlacedAt > '2025-01-01'
            """;

        return connection.Query<ShopOrder>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input class becomes its own entity file in namespace Shop; the entity files hold only plain properties, because Dapper needs no mapping attributes.",
    "The NHibernate 'virtual' modifiers were dropped, since Dapper uses no proxies; property names and types are kept.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; this does not change what is read from the database.",
    "The Shop.hbm.xml mapping has no Dapper counterpart and produces no file. Its table, schema and column names are carried by the SQL text, and column names equal property names, so Dapper maps them without aliases.",
    "Only FindResult uses a table, so only its SQL text carries the {{schema}} placeholder, as ShopOrders; no table annotation exists in Dapper.",
    "The query class is named FindResultQuery in file FindResult.cs; the method is FindResult, with only the IDbConnection parameter, as the calling contract requires.",
    "The HQL 'o.PlacedAt > '2025-01-01'' is translated to the same T-SQL literal, which SQL Server converts to datetime. The ISO yyyy-mm-dd form is read the same regardless of the mdy date format and us_english language settings.",
    "PlacedAt is assumed to be a datetime or datetime2 column, and IsCancelled a bit column, as NHibernate's default SQL Server mapping of DateTime and Boolean produces.",
    "The query has no ORDER BY, since the order of rows is not compared.",
    "Sku is read as a .NET string; the AnsiString mapping only affects the column type on the database side, not the read value.",
    "The method passes an empty anonymous object as parameters, because it has no parameters of its own.",
    "No tool was run, no file was read or written, and no web source was consulted."
  ]
}
```