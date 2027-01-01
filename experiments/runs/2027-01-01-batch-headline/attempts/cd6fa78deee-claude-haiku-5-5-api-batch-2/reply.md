FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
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
        SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
        FROM {{schema}}.ShopOrderLines
        WHERE ProductId IN (1, 2, 3)
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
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
    "Each Java entity becomes one C# class with the same name, in namespace Shop, with one property per mapped column, named as the column.",
    "Dapper needs no mapping attributes. The [Table] attribute from System.ComponentModel.DataAnnotations.Schema only records the table and schema; Dapper ignores it, and it is part of the BCL, so no package is added.",
    "Java Integer and boolean columns are mapped to int and bool. Columns without nullable=false (ParentDepartmentId, Notes) are mapped to nullable types (int? and string?). Non-nullable string columns are initialized to string.Empty to avoid nullable warnings.",
    "Java BigDecimal maps to decimal and LocalDateTime maps to DateTime. The SQL column types were not given, so the SQL types are assumed to be compatible (for example decimal and datetime2).",
    "The nested CustomerOrderId, OrderLineId and OrderLineAllocationId key classes (the @IdClass types) are not translated. Dapper has no identity map or composite key mechanism, so the key is just the set of properties. Their equals and hashCode have no counterpart in the query.",
    "The JPQL 'select ol from ShopOrderLine ol where ol.ProductId in (1, 2, 3)' is translated to a T-SQL SELECT of all seven columns from {{schema}}.ShopOrderLines with WHERE ProductId IN (1, 2, 3). The literals are kept as in the source, since the source has no parameters.",
    "The query class is named FindResultQuery because a nested or enclosing class cannot share the name of its method (FindResult); the method is named FindResult as the spec requires.",
    "The query uses Dapper's buffered Query<T> and returns a List<ShopOrderLine> via ToList(). The command timeout is left to the caller's environment.",
    "The SQL identifiers are unquoted and the {{schema}} placeholder is written unquoted in the FROM clause. The caller replaces the placeholder before compiling.",
    "Row order is not compared, so the query has no ORDER BY clause."
  ]
}
```