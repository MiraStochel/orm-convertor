FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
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
    public string Name { get; set; } = null!;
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
        FROM [{{schema}}].[ShopOrders]
        WHERE [PlacedAt] > '2025-01-01'
        """;

    public static List<ShopOrder> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrder>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL query FindResult is translated to a T-SQL SELECT over [{{schema}}].[ShopOrders] that reads the five columns in the order given; the HQL string literal '2025-01-01' is kept as an inline SQL literal, which SQL Server implicitly converts to DATETIME2 as 2025-01-01T00:00:00 (ISO format, independent of DATEFORMAT).",
    "The query has no ORDER BY, because the HQL has none and the order of rows is not compared.",
    "The query method is FindResult in the static class FindResultQuery in namespace Shop; the file is FindResult.cs.",
    "Entities are plain classes with one file per class; the virtual modifiers of the NHibernate version are dropped because no proxies are used.",
    "Non-nullable reference-type properties are initialised with null! to avoid nullable warnings under nullable reference types; the property types themselves are unchanged (string, int, int?, decimal, bool, DateTime).",
    "Dapper maps result columns to properties by name with its default case-insensitive matching, and the column names equal the property names.",
    "Composite keys, foreign keys and the other mapped tables have no query in this input; they are translated only as entity classes, and no navigation properties are added because Dapper does not use them.",
    "Connection.Query<ShopOrder> is buffered by default, so ToList() returns a list of the rows read before the method returns.",
    "Using directives beyond those named in the role description are not needed: System, System.Collections.Generic and System.Linq are implicit usings, and the entity files rely on System for DateTime through the implicit using."
  ]
}
```