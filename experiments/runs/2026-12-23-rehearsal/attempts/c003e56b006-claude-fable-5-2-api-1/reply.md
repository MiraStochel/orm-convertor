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
using System;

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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql =
        "SELECT p.ProductName AS ProductName, p.UnitPrice AS UnitPrice " +
        "FROM {{schema}}.ShopProducts AS p " +
        "WHERE p.ProductId IN (" +
        "SELECT ol.ProductId FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5 " +
        "UNION " +
        "SELECT l.ToProductId FROM {{schema}}.ShopProductLinks AS l WHERE l.FromProductId = 4" +
        ")";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        IEnumerable<dynamic> rows = connection.Query(Sql);
        return rows.ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The static class holding the query method is named FindResultQuery, because C# does not allow a method to have the same name as its enclosing type; the method itself is named FindResult as the input names the query.",
    "The schema placeholder {{schema}} is written without bracket quoting, as Hibernate emits the schema name unquoted; the real schema name is assumed to be a regular T-SQL identifier.",
    "Identifier and non-nullable columns of Java type Integer, int or boolean are mapped to non-nullable C# int and bool; Integer columns without nullable = false that are not part of a key (ShopDepartment.ParentDepartmentId) are mapped to int?.",
    "String columns marked nullable = false are mapped to non-nullable string initialised with string.Empty; other String columns are mapped to string?.",
    "BigDecimal is mapped to decimal and LocalDateTime to DateTime.",
    "The nested IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because Dapper has no notion of a composite identifier class and no query uses them; the key columns remain plain properties of the entity classes.",
    "Dapper has no table mapping attributes, so the entity classes carry no annotations; the table and schema names appear only in the SQL text.",
    "The projection columns are aliased ProductName and UnitPrice so that the dynamic rows expose exactly these field names."
  ]
}
```