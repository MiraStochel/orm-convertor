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
    public System.DateTime PlacedAt { get; set; }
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

FILE: FindJoinOverTwoColumnsMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindJoinOverTwoColumnsMapper
{
    private const string Sql = """
        SELECT ol.Description AS Text, o.CustomerId AS CustomerId
        FROM {{schema}}.ShopOrderLines AS ol
        INNER JOIN {{schema}}.ShopOrders AS o ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
        WHERE o.CustomerId > 0
        """;

    public static List<dynamic> FindJoinOverTwoColumns(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation and not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity property types follow the SQL column types and nullability of the tables (NOT NULL to int/string/bool/decimal/System.DateTime, NULL to int?/string?), not the Java wrapper types, because the columns are what Dapper maps.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types; nullable columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes, ShopDepartments.ParentDepartmentId) are typed string? and int?.",
    "System.DateTime is written fully qualified in the entity so that entity files need no using directive.",
    "ShopMapper.xml contains only resultMap definitions and no query. Its mappings are covered by the entity classes and Dapper's default name-based mapping, so it produces no query file.",
    "Java classes map one-to-one to entity classes in namespace Shop, named as in the input (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink).",
    "The only query, findJoinOverTwoColumns, is translated as a projection per the stated contract: it returns List<dynamic> with the columns Text and CustomerId, not ShopOrderLine objects as its MyBatis resultType would give. The projection is built with Query<dynamic>(...).ToList().",
    "The query method is named FindJoinOverTwoColumns and takes only IDbConnection connection, since the source query has no parameters. Its static class is named FindJoinOverTwoColumnsMapper (the class cannot share the method's name).",
    "The SQL is the source SQL with &gt; unescaped to >, and {{schema}}.ShopOrderLines and {{schema}}.ShopOrders as the table references, with no ORDER BY, since the row order is not compared.",
    "System, System.Collections.Generic and System.Linq come from the caller's implicit usings, so the query file only adds using Dapper; and using System.Data;.",
    "The SQL is held in a C# 11 raw string literal so that it stays readable across lines."
  ]
}
```