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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT o.[CompanyId] AS [CompanyId],
       o.[OrderId] AS [OrderId],
       DATEADD(day, 30, o.[PlacedAt]) AS [DueAt],
       DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS DATETIME2(3)), o.[PlacedAt]) AS [HoursFromNewYear]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS DATETIME2(3))) > 0";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps columns to properties by name and ignores attributes, so the entity classes carry the table mapping only as a System.ComponentModel.DataAnnotations.Schema.TableAttribute with the schema {{schema}}; the attribute is not read by Dapper.",
    "The composite-key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) of the Java source are not translated into C# classes, because Dapper needs no key types and no query uses them.",
    "Entity property names are the Java field names without the leading underscore-free change; they are the column names, as the input has them.",
    "Nullable columns (Notes, ParentDepartmentId) map to nullable C# types; NOT NULL string columns are initialised to string.Empty to avoid nullable warnings; NOT NULL int, decimal and bit columns map to int, decimal and bool.",
    "Java LocalDateTime maps to System.DateTime and java.math.BigDecimal maps to System.Decimal.",
    "The Hibernate HQL entity ShopOrder is read from the table [{{schema}}].[ShopOrders] with alias o.",
    "timestampadd(day, 30, x) is translated to DATEADD(day, 30, x), and timestampdiff(unit, a, b) to DATEDIFF(unit, a, b), which is how the Hibernate SQL Server dialect renders them.",
    "The JDBC timestamp literals {ts '...'} are rendered as CAST('...T00:00:00' AS DATETIME2(3)) using the unambiguous ISO 8601 form, so they are independent of DATEFORMAT and language.",
    "The FindResult query has no parameters; the method takes only the connection and the Dapper call passes an empty anonymous object.",
    "The FindResult method returns List<dynamic> and the class holding it is named FindResultQuery, because the method name FindResult is already used by the public static method.",
    "The query is executed as written with no ORDER BY, because the order of the rows is not compared.",
    "The DATEDIFF hour and day counts are boundary counts, as Hibernate's timestampdiff produces on SQL Server."
  ]
}
```