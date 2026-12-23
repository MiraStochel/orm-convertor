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

    public class CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }
    }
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

    public class OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }
    }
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

    public class OrderLineAllocationId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }
    }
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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"SELECT p.ProductName, p.UnitPrice FROM {{schema}}.ShopProducts AS p WHERE p.ProductId IN (SELECT ol.ProductId FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5 UNION SELECT l.ToProductId FROM {{schema}}.ShopProductLinks AS l WHERE l.FromProductId = 4)";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain classes with get/set properties and no mapping attributes, as the role requires; the {{schema}} placeholder therefore appears only in the SQL text of the query.",
    "Java Integer primary-key fields are mapped to int; nullable Java Integer fields are mapped to int?; nullable String fields to string?; non-nullable String fields to string initialized to string.Empty; boolean to bool; int to int; BigDecimal to decimal; LocalDateTime to DateTime.",
    "The IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes of their entity classes, with properties only; the Java equals/hashCode overrides are not translated because Dapper does not use them.",
    "The query class is named FindResultQuery, because a class named FindResult cannot hold a method named FindResult in C#; the method name FindResult is kept.",
    "The JPQL subquery with UNION is read as a set union of the two selected column lists, and it is translated to the T-SQL UNION (duplicate-removing) inside the IN predicate. Since IN is insensitive to duplicates, the result rows are the same.",
    "The JPQL aliases p, ol and l are kept as T-SQL aliases; the literals 5 and 4 are kept inline, because FindResult takes no parameters.",
    "The table names ShopProducts, ShopOrderLines and ShopProductLinks are written with the {{schema}} placeholder as the schema prefix, and the column names are used as in the entity mappings.",
    "The query returns dynamic rows via connection.Query<dynamic>(sql).ToList(), so the rows carry the column names ProductName and UnitPrice.",
    "The entity files and the query file use only the usings they need beyond the implicit ones: the query file has using Dapper and using System.Data; System.Collections.Generic and System.Linq are relied on as implicit usings.",
    "The Java entity classes are translated one-to-one to one C# class per file, in the namespace Shop."
  ]
}
```