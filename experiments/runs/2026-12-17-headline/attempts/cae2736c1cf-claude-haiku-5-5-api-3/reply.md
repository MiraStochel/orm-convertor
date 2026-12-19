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

FILE: FindDateArithmetic.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDateArithmeticQuery
{
    public static List<dynamic> FindDateArithmetic(IDbConnection connection)
    {
        const string sql = @"
SELECT o.CompanyId AS CompanyId,
       o.OrderId AS OrderId,
       DATEADD(day, 30, o.PlacedAt) AS DueAt,
       DATEDIFF(hour, CAST('2025-01-01 00:00:00' AS datetime2), o.PlacedAt) AS HoursFromNewYear
FROM {{schema}}.ShopOrders AS o
WHERE DATEDIFF(day, o.PlacedAt, CAST('2025-03-01 00:00:00' AS datetime2)) > 0";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer primary and non-null key columns are mapped to int; nullable columns (Notes, ParentDepartmentId) to string? and int?.",
    "Java boolean maps to bool, LocalDateTime to DateTime, BigDecimal to decimal, String with nullable=false to string initialized to string.Empty.",
    "Entity properties keep the Java field names (capitalized), so they match the column names exactly.",
    "Entity classes carry System.ComponentModel.DataAnnotations.Schema.TableAttribute with Schema = \"{{schema}}\" to record the table schema; Dapper does not read it. Composite keys are not annotated, because Dapper needs no key metadata.",
    "The Java @IdClass composite-key classes are not translated as separate types; they have no role in Dapper queries.",
    "The JPQL timestampadd(day, 30, PlacedAt) is translated to DATEADD(day, 30, PlacedAt), which returns the datetime2 type of PlacedAt.",
    "The JPQL timestampdiff(unit, a, b) is translated to T-SQL DATEDIFF(unit, a, b), the usual Hibernate SQL Server mapping.",
    "The JDBC timestamp literals {ts '...'} are translated to CAST('...' AS datetime2) to avoid implicit string-to-date conversion inside DATEDIFF.",
    "The projection is read with Query<dynamic> and returned as List<dynamic>; the class is named FindDateArithmeticQuery because a member cannot share its enclosing class name.",
    "The SQL uses the table names ShopOrders with the schema placeholder {{schema}} written in front of them, as required.",
    "No parameters are needed for FindDateArithmetic, so the method takes only the connection; the date literals are fixed in the SQL as in the source."
  ]
}
```