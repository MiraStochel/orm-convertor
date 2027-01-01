FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int? CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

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

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

    public class CustomerOrderId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }
    }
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

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public class OrderLineId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }
    }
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

    public class OrderLineAllocationId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public int? AllocationId { get; set; }
    }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int? ProductId { get; set; }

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
    public int? DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopDepartment> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
            FROM {{schema}}.ShopDepartments AS d
            WHERE d.DepartmentId < ALL (
                SELECT c.ParentDepartmentId
                FROM {{schema}}.ShopDepartments AS c
                WHERE c.DepartmentId > d.DepartmentId)
            """;

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Integer fields are mapped to int? in C#, following the boxed Java type, regardless of nullable=false; int and boolean map to int and bool; BigDecimal maps to decimal; LocalDateTime maps to DateTime.",
    "String columns with nullable=false map to non-nullable string initialized to string.Empty; nullable String columns map to string?.",
    "The nested key classes of the IdClass declarations (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as public nested classes with properties only; they are not used by any query, and their equals/hashCode methods are not translated because Dapper does not need them.",
    "Entity files carry no table or schema annotation because Dapper does not read mappings; the schema {{schema}} appears only in the SQL text of the query.",
    "The JPQL query is translated to a T-SQL query over {{schema}}.ShopDepartments with the same correlated subquery and a < ALL predicate; ALL over an empty set is true, and a NULL ParentDepartmentId in the subquery makes the comparison unknown, which excludes the row, as in the JPQL semantics under SQL three-valued logic.",
    "The query returns whole ShopDepartment entities; the selected columns are DepartmentId, ParentDepartmentId and Name, which are the table's columns, and Dapper maps them by name.",
    "The query class is named FindResultQuery because a C# class cannot share the name of its method; the method is named FindResult as in the input.",
    "No ORDER BY is added, since the caller does not compare the order of rows.",
    "The SQL is written as a raw string literal and passes no parameters, because FindResult has no parameters beyond the connection."
  ]
}
```